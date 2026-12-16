using Microsoft.EntityFrameworkCore;
using RiskManagement.Infrastructure.Persistence;
using Row = System.Collections.Generic.Dictionary<string,object>;

namespace DelphiTransfer;

internal static class SelfTest
{
    public static void Run()
    {
        const string offline="Server=localhost;Database=Offline;Integrated Security=true";
        using var db=new RiskManagementCommandContext(
            new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(offline).Options);
        using var source=new SourceDb(new DbContextOptionsBuilder<SourceDb>().UseSqlServer(offline).Options);
        using var um=new DirectoryLookup(new DbContextOptionsBuilder<DirectoryLookup>().UseSqlServer(offline).Options);
        using var old=new LegacyDirectory(new DbContextOptionsBuilder<LegacyDirectory>().UseSqlServer(offline).Options);
        Require(um.Links().ToQueryString().Contains("UserPositions"),"UserManagement assignments");
        Require(old.Set<LegacyDirectory.Person>().ToQueryString().Contains("PersonelNo"),"Legacy personnel");
        var user=Guid.NewGuid();
        var position=Guid.NewGuid();
        var second=Guid.NewGuid();
        var unit=Guid.NewGuid();
        var directory=new Dictionary<string,HashSet<Guid>> { ["Users"]=[user], ["Units"]=[unit], ["Positions"]=[position,second] };
        var map=new Mapping { DefaultPosition=position,ImportUser=user,SharedTables=["TblForms","ProcessDorehHdr"] };
        map.Owners["ProcessDorehHdr/1"]=second;
        var plan=new Plan(db,map,directory);
        Require(plan.Ordered.Count==71 && plan.Ordered.Sum(b=>b.Table.Columns.Length)==451,"Coverage");
        foreach(var batch in plan.Ordered)
        {
            var table=batch.Table;
            string sql=source.Read(table).ToQueryString();
            var row=Sample(table);
            foreach(var column in table.Columns)
                Require(sql.Contains("["+column.Name+"]"),table.Source+"."+column.Name);
            plan.Discover(table,row);
            foreach(var k in map.References.Keys.ToList())
                map.References[k]=directory[k.Split('/')[0]].First();
            plan.Add(table,row);
            if(table.Source=="TblForms")
                foreach(int n in new[]{3,4,5}) plan.Add(table,new Row(row){[table.Key.Name]=n});
            if(table.Source=="VentureControli")
                foreach(int n in new[]{4,5}) plan.Add(table,new Row(row){[table.Key.Name]=n,["TblFormsId"]=n});
        }
        plan.Resolve();
        Require(plan.ErrorCount==0,string.Join(" | ",plan.Errors));
        foreach(var b in plan.Ordered)
        {
            using var data=Destination.Buffer(b);
            Require(data.Rows.Count>0,b.Table.Source);
            foreach(var row in b.Rows)
            {
                foreach(var key in row.Keys) Require(b.Entity.FindProperty(key)!=null,b.Table.Source+"."+key);
                Require((int)row["IsLocked"]==3 && (int)row["LegacyId"]>0,"legacy ID");
                foreach(var (field,parent) in b.Parents)
                    if(row.TryGetValue(field,out var id))
                        Require(plan.Ordered.Single(x=>x.Table.Destination==parent).Rows
                            .Any(p=>p["Id"].Equals(id)&&p["PositionGuid"].Equals(row["PositionGuid"])),field);
            }
        }
        Require(plan.BySource["TblForms"].Copies.Count==1,"Shared lookup");
        Require(plan.BySource["EnvTemplateActivity"].Rows.Single()["UnitGuid"].Equals(unit),"Unit");
        var targets=new[]{"VentureId","EnvironmentalAssessmentDetailId","JobHazardId"};
        foreach(var (row,i) in plan.BySource["VentureControli"].Rows.Select((r,i)=>(r,i)))
            Require(targets.Count(row.ContainsKey)==1 && row.ContainsKey(targets[i]),"Control target");
        Require(!plan.BySource["WorkFlow"].Rows.Single().ContainsKey("Stage"),"History");
        foreach(string table in new[]{"RiskType","Probability","Consequence"})
            Require((bool)plan.BySource[table].Rows.Single()["HasLegacyReferences"],table);
        var bad=new Plan(db,new Mapping { DefaultPosition=position,ImportUser=user },directory);
        foreach(string table in new[]{"RiskType","RiskDtl","TblForms","TblForms","Probability","VentureControli"})
        {
            var t=Table.All[table];
            var row=Sample(t);
            if(table=="VentureControli") row["TblFormsId"]=99;
            if(table=="Probability") row["Probability_Abbreviation"]="AB";
            bad.Add(t,row);
        }
        bad.Resolve();
        foreach(string text in new[]{"Orphan","duplicate key","invalid Units","ControlForms","exceeds"})
            Require(bad.Errors.Any(s=>s.Contains(text)),text);
        Console.WriteLine("SELF-TEST OK: 71 SQL projections, 451 columns, target buffers, position lookups, FK checks, control forms 3/4/5, rejected invalid data.");
    }

    private static Row Sample(Table table)
    {
        var row=new Row();
        foreach(var c in table.Columns)
        {
            object sample=c.SqlType switch
            {
                "int"=>1, "smallint"=>(short)1, "tinyint"=>(byte)1, "float"=>1.5, "bit"=>true,
                "char(10)"=>"1405/01/01", "char(8)"=>"08:00:00", _=>"A"
            };
            row[c.Name]=sample;
        }
        if(table.Source=="VentureControli") row["TblFormsId"]=3;
        return row;
    }

    private static void Require(bool ok,string reason)
    {
        if(!ok) throw new InvalidDataException("Self-test failed: "+reason);
    }
}
