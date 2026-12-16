using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using RiskManagement.Infrastructure.Persistence;
using Row = System.Collections.Generic.Dictionary<string,object>;

namespace DelphiTransfer;

internal sealed class Mapping
{
    public Guid DefaultPosition { get; set; }
    public Guid ImportUser { get; set; }
    public Dictionary<string, Guid> Owners { get; set; } = [];
    public SortedDictionary<string, Guid> References { get; set; } = [];
    public Dictionary<int,int> ControlForms { get; set; } = [];
    public string[] SharedTables { get; set; } = [];
    public Dictionary<string,int> SourceCounts { get; set; } = [];
}

internal sealed class Batch(Table table, IEntityType entity)
{
    public readonly Table Table = table;
    public readonly IEntityType Entity = entity;
    public readonly Dictionary<int,Row> Original = [];
    public readonly List<Row> Rows = [];
    public readonly Dictionary<(int,Guid),Row> Copies = [];
    public int High;
    public IEnumerable<(string Field,string Table)> Parents => Entity.GetForeignKeys().Select(fk =>
        (fk.Properties.Single(p => p.Name != "PositionGuid").Name, fk.PrincipalEntityType.GetTableName()!));
}

internal sealed class Plan
{
    private readonly Mapping map;
    private readonly Dictionary<string,HashSet<Guid>> directory;
    public readonly List<Batch> Ordered = [];
    public readonly Dictionary<string,Batch> BySource = [];
    private readonly Dictionary<string,Batch> byDestination = [];
    private readonly DateTime created = DateTime.UtcNow;
    public readonly List<string> Errors = [];
    public int ErrorCount { get; private set; }
    private void Error(string message)
    {
        ErrorCount++;
        if (Errors.Count < 100) Errors.Add(message);
    }

    // Only approved reference data can be replicated for a second position.
    private static readonly HashSet<string> Shareable =
    [
        "TblForms","FlwProcessBox","ProcessDorehHdr","RiskType","Probability","Consequence",
        "RiskTypeInside","Approach","ForceRisk","GradeRisk","RiskForms","Impact","Tbl_Probability",
        "Imediacy","Durance","Intensity","Compatibility","Complexity","DominoAffect","VenturePeriod",
        "VentureColumnName","AffectDomain","VentureControliState","VentureControliType","VentureResponse",
        "Strategies","StraImpactItem","HazarsType","JobHazardsPeriod","EnvActivity","ParameterFeatureEffects"
    ];

    public Plan(RiskManagementCommandContext db, Mapping mapping, Dictionary<string,HashSet<Guid>> people)
    {
        map=mapping;
        directory=people;
        foreach (var table in Table.All.Values)
        {
            var entity=db.Model.GetEntityTypes().Single(e=>e.GetTableName()==table.Destination);
            foreach (var c in table.Columns)
                if (entity.FindProperty(c.Property)==null) throw new InvalidDataException(table.Source+"."+c.Property);
            var batch = new Batch(table,entity);
            BySource.Add(table.Source,batch);
            byDestination.Add(table.Destination,batch);
        }
        foreach (string name in map.SharedTables)
            if (!Shareable.Contains(name)) Error("Not a shareable lookup: "+name);
        var remaining=BySource.Values.ToList();
        while (remaining.Count>0)
        {
            var next=remaining.FirstOrDefault(b=>b.Parents.All(p=>Ordered.Contains(byDestination[p.Table])))
                ?? throw new InvalidDataException("Circular table dependency");
            Ordered.Add(next);
            remaining.Remove(next);
        }
    }

    public void Discover(Table t, Row row)
    {
        int id=t.Id(row);
        foreach (var c in t.Columns.Where(x=>x.External))
        {
            var value=row[c.Name];
            if (value!=null || (!BySource[t.Source].Entity.FindProperty(c.Property)!.IsNullable &&
                c.Property is not ("PositionGuid" or "CreatedBy")))
                map.References.TryAdd(c.Mapping(t.Source,value,id),Guid.Empty);
        }
        if (t.Source=="VentureControli" && row["TblFormsId"] is not (3 or 4 or 5))
            map.ControlForms.TryAdd(id,0);
    }

    private Guid Verified(string type, Guid guid, string key)
    {
        if (guid==Guid.Empty || !directory[type].Contains(guid)) Error($"Missing or invalid {type} GUID: {key}");
        return guid;
    }

    public void Add(Table t, Row input)
    {
        int id=t.Id(input);
        var b=BySource[t.Source];
        var key=$"{t.Source}/{id}";
        if (id<=0 || b.Original.ContainsKey(id)) { Error($"Invalid or duplicate key {key}"); return; }
        var row=new Row
        {
            ["Id"]=id, ["LegacyId"]=id, ["Guid"]=Guid.NewGuid(), ["Revision"]=1L,
            ["Created"]=created, ["CreatedBy"]=map.ImportUser, ["IsActive"]=1, ["IsRemoved"]=false, ["IsLocked"]=3
        };
        if(b.Entity.FindProperty("HasLegacyReferences")!=null) row["HasLegacyReferences"]=false;
        foreach(var c in t.Columns.Where(x=>!x.Key))
        {
            var v=input[c.Name];
            var prop=b.Entity.FindProperty(c.Property)!;
            if (c.External)
            {
                if(v==null && (prop.IsNullable || c.Property is "CreatedBy" or "PositionGuid")) continue;
                string refKey=c.Mapping(t.Source,v,id);
                row[c.Property]=Verified(c.Directory,map.References.GetValueOrDefault(refKey),refKey);
                continue;
            }
            if(v==null) continue;
            if(v is string text && t.Source is "RiskType" or "Probability" or "Consequence") v=text.Trim();
            var type=Nullable.GetUnderlyingType(prop.ClrType)??prop.ClrType;
            row[c.Property]=type.IsInstanceOfType(v)?v:Convert.ChangeType(v,type,System.Globalization.CultureInfo.InvariantCulture);
        }
        if (t.Source=="VentureControli")
        {
            var form=row.GetValueOrDefault("FormDefinitionId") is int f ? f : 0;
            if(form is not (3 or 4 or 5)) form=map.ControlForms.GetValueOrDefault(id);
            if(form is not (3 or 4 or 5) || !row.Remove("VentureId",out var target))
            {
                Error($"{key}: check Venture_Fkey and ControlForms (3,4,5)");
                return;
            }
            row["FormDefinitionId"]=form;
            row[form==3?"VentureId":form==4?"EnvironmentalAssessmentDetailId":"JobHazardId"]=target;
        }
        if(t.Source=="WorkFlow" && row.TryGetValue("SenderPositionGuid",out var sender))
            row["PositionGuid"]=sender;
        var assigned=map.Owners.GetValueOrDefault(key,map.Owners.GetValueOrDefault(t.Source,map.DefaultPosition));
        if(!row.ContainsKey("PositionGuid")) row["PositionGuid"]=assigned;
        else if(map.Owners.ContainsKey(key) && !row["PositionGuid"].Equals(assigned)) Error(key+": conflicting owner");
        Verified("Positions",(Guid)row["PositionGuid"],key);
        Verified("Users",(Guid)row["CreatedBy"],key);
        foreach(var p in b.Entity.GetProperties())
        {
            var value=row.GetValueOrDefault(p.Name);
            if (!p.IsNullable && (value==null || value is string s && string.IsNullOrWhiteSpace(s)))
                Error($"{key}: required {p.Name}");
            if(value is string str && p.GetMaxLength() is int max && str.Length>max)
                Error($"{key}: {p.Name} exceeds {max}");
        }
        b.Original.Add(id,row);
        b.High=Math.Max(id,b.High);
        b.Rows.Add(row);
    }

    public void Resolve()
    {
        foreach(var owner in map.Owners.Keys)
        {
            var parts=owner.Split('/');
            if (!BySource.TryGetValue(parts[0],out var batch) || parts.Length>2 ||
                parts.Length==2 && (!int.TryParse(parts[1],out int id)||!batch.Original.ContainsKey(id)))
                Error("Unknown owner override: "+owner);
        }

        // Visit children first so replicated lookup rows also resolve their own parents.
        foreach(var batch in Ordered.AsEnumerable().Reverse())
        {
            var parents=batch.Parents.ToArray();
            foreach(var row in batch.Rows)
            foreach(var (field,name) in parents)
            {
                if(!row.TryGetValue(field,out var value)) continue;
                var parent=byDestination[name];
                int oldId=(int)value;
                var pos=(Guid)row["PositionGuid"];
                var key=$"{batch.Table.Source}/{row["LegacyId"]}.{field} -> {parent.Table.Source}/{oldId}";
                if(!parent.Original.TryGetValue(oldId,out var target))
                {
                    Error("Orphan: "+key);
                    continue;
                }
                if(!pos.Equals(target["PositionGuid"]))
                {
                    if (!map.SharedTables.Contains(parent.Table.Source))
                    {
                        Error("Different positions: "+key);
                        continue;
                    }
                    if(!parent.Copies.TryGetValue((oldId,pos),out var copy))
                    {
                        copy=new Row(target) { ["Id"]=checked(++parent.High), ["Guid"]=Guid.NewGuid(), ["PositionGuid"]=pos };
                        parent.Copies.Add((oldId,pos),copy);
                        parent.Rows.Add(copy);
                    }
                    row[field]=copy["Id"];
                    target=copy;
                }
                if (target.ContainsKey("HasLegacyReferences")) target["HasLegacyReferences"]=true;
                if(batch.Table.Source=="EnvTemplateActivity" && name=="EnvironmentalTemplateUnits" &&
                   target.TryGetValue("UnitGuid",out var unit)) row["UnitGuid"]=unit;
            }
        }
        foreach (var b in Ordered)
        foreach (var index in b.Entity.GetIndexes().Where(i=>i.IsUnique))
        {
            var fields=index.Properties.Select(p=>p.Name).ToArray();
            var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var row in b.Rows)
            {
                if(fields.Any(f=>!row.ContainsKey(f))) continue;
                if(!seen.Add(string.Join("\u001f",fields.Select(f=>row[f].ToString()?.TrimEnd()))))
                    Error($"{b.Table.Source}/{row["LegacyId"]}: duplicate {string.Join(",",fields)}");
            }
        }
    }
}
