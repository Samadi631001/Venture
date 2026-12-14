using RiskManagement.Infrastructure.Persistence;
using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.RiskTypeAgg;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("Checks")]
namespace RiskManagement;

// Only used by the offline import command, never registered with the web host.
public static class LegacyImport
{
    public record Assignment(int LegacyId, Guid PositionGuid, Guid? UnitGuid, Guid? CreatedByUserGuid = null);
    public record Map(Assignment[] RiskTypes, Assignment[] Probabilities, Assignment[] Consequences);
    internal sealed class Source(DbContextOptions<Source> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder b)
        {
            Table("RiskType", "RiskType_Pkey", "RiskType_Desc");
            Table("Probability", "Probability_Pkey", "Probability_FarsiDesc", "Probability_Abbreviation",
                "Probability_LatinDesc","Probability_Comment");
            Table("Consequence", "Consequence_Pkey", "Consequence_FarsiDesc", "Consequence_Number",
                "Consequence_LatinDesc","Consequence_Comment");
            Table("RiskMain","RiskType_Fkey");
            Table("RiskDtl","RiskType_Fkey","Probability_Fkey","Consequence_Fkey");
            Table("GradeRisk","Probability_Fkey","Consequence_Fkey");
            Table("RiskAnalize","Probability_Fkey","Consequence_Fkey");
            Table("RiskAnalizeLog","Probability_BeforeFkey","Consequence_BeforeFkey","Consequence_AfterFkey");
            void Table(string name, params string[] columns)
            {
                var entity = b.SharedTypeEntity<Dictionary<string,object>>(name);
                entity.HasNoKey().ToTable(name,"dbo", t => t.ExcludeFromMigrations());
                foreach (var c in columns)
                {
                    if (c.EndsWith("key") || c.EndsWith("_Number")) entity.IndexerProperty<int?>(c);
                    else entity.IndexerProperty<string>(c).IsRequired(false);
                }
            }
        }
        public IQueryable<Dictionary<string,object>> Rows(string table) =>
            Set<Dictionary<string,object>>(table).AsNoTracking();
        public async Task<HashSet<int>> References(string kind, params string[] tables)
        {
            var ids = new HashSet<int>();
            foreach (var table in tables)
            {
                var column = kind + "_Fkey";
                var name = table;
                if(table.StartsWith("Log"))
                {
                    name = "RiskAnalizeLog";
                    column = kind + "_" + table[3..] + "Fkey";
                }
                var keys = await Rows(name).Select(x=>EF.Property<int?>(x,column)).Distinct().ToListAsync();
                ids.UnionWith(keys.OfType<int>());
            }
            return ids;
        }
    }

    public static async Task Run(string source, string destination, string path)
    {
        var map = JsonSerializer.Deserialize<Map>(await File.ReadAllTextAsync(path)) ?? throw new InvalidDataException();
        await using var old = new Source(new DbContextOptionsBuilder<Source>().UseSqlServer(source).Options);
        await using var db = new RiskManagementCommandContext(
            new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(destination).Options);
        await using var transaction = await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        if (await db.RiskTypes.AnyAsync() || await db.Probabilities.AnyAsync() || await db.Consequences.AnyAsync())
            throw new InvalidOperationException("Import requires empty catalogs.");
        await Copy("RiskType",map.RiskTypes,await old.References("RiskType","RiskMain","RiskDtl"));
        await Copy("Probability",map.Probabilities,await old.References("Probability","RiskDtl","GradeRisk","RiskAnalize","LogBefore"));
        await Copy("Consequence",map.Consequences,await old.References("Consequence","RiskDtl","GradeRisk","RiskAnalize","LogBefore","LogAfter"));
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        async Task Copy(string kind, Assignment[] assignments, HashSet<int> usage)
        {
            var rows = (await old.Rows(kind).ToListAsync()).ToDictionary(x=>(int)x[kind+"_Pkey"]);
            if (!rows.Keys.ToHashSet().SetEquals(assignments.Select(x=>x.LegacyId)) ||
                !usage.IsSubsetOf(rows.Keys) || assignments.Any(x=>x.PositionGuid==Guid.Empty) ||
                (kind=="RiskType" && assignments.Length!=rows.Count))
                throw new InvalidDataException($"Invalid assignments or orphaned references in {kind}");
            foreach(var a in assignments)
            {
                var record = rows[a.LegacyId];
                string? Field(string suffix) => record[kind+"_"+suffix] as string;
                var title = Field(kind=="RiskType"?"Desc":"FarsiDesc")?.Trim();
                var used = usage.Contains(a.LegacyId);
                if(string.IsNullOrWhiteSpace(title) || title.Length>(kind=="RiskType"?300:50))
                    throw new InvalidDataException($"Invalid title {kind} {a.LegacyId}");
                switch(kind)
                {
                    case "RiskType":
                        if(a.UnitGuid is not Guid unit || unit==Guid.Empty) throw new InvalidDataException("Missing unit");
                        var riskType = new RiskType(a.CreatedByUserGuid ?? Guid.Empty, a.PositionGuid, title, unit);
                        riskType.MarkImported(a.LegacyId, used);
                        db.RiskTypes.Add(riskType);
                        break;
                    case "Probability":
                        var code = Field("Abbreviation");
                        if(string.IsNullOrWhiteSpace(code) || code.Length!=1) throw new InvalidDataException("Invalid abbreviation");
                        var probability = new Probability(a.CreatedByUserGuid ?? Guid.Empty, a.PositionGuid, title, code, Field("LatinDesc"), Field("Comment"));
                        probability.MarkImported(a.LegacyId, used);
                        db.Probabilities.Add(probability);
                        break;
                    case "Consequence":
                        if(record["Consequence_Number"] is not int number) throw new InvalidDataException("Missing number");
                        var consequence = new Consequence(a.CreatedByUserGuid ?? Guid.Empty, a.PositionGuid, title, number, Field("LatinDesc"), Field("Comment"));
                        consequence.MarkImported(a.LegacyId, used);
                        db.Consequences.Add(consequence);
                        break;
                }
            }
        }
    }
}
