using RiskManagement.Domain.WorkflowAgg;
using RiskManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Data.Sqlite;
using RiskManagement;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskDetailAgg;

internal static class SchemaChecks
{
    private sealed record Scope(Guid PositionGuid) : IPositionContext
    {
        public Guid UserGuid => Guid.Empty;
    }

    public static async Task Run()
    {
        await using var conn = new SqliteConnection("Data Source=:memory:;Foreign Keys=True");
        await conn.OpenAsync();
        var write = new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlite(conn).Options;
        var read = new DbContextOptionsBuilder<RiskManagementQueryContext>().UseSqlite(conn).Options;
        var a = new Scope(Guid.NewGuid());
        var b = new Scope(Guid.NewGuid());
        await using var db = new RiskManagementCommandContext(write,a);
        await using var other = new RiskManagementCommandContext(write,b);
        await using var query = new RiskManagementQueryContext(read,a);
        await using var outside = new RiskManagementQueryContext(read,b);
        await db.Database.EnsureCreatedAsync();

        var list = File.ReadLines(Path.Combine(AppContext.BaseDirectory,"SchemaTables.csv")).Skip(1)
            .Select(x => x.Split(',')).ToDictionary(x => x[0],x => x[1]);
        if (list.Count != 71) throw new Exception("Table count changed");
        foreach (var model in new[] { db.Model, query.Model })
        {
            var entities = model.GetEntityTypes().ToDictionary(e=>e.GetSchemaQualifiedTableName()!);
            if (entities.Values.Any(e => new[] { "SYSTEM20", "SYSTEM21", "Tbl_Personel", "Tbl_Office" }.Contains(e.GetTableName(), StringComparer.OrdinalIgnoreCase)))
                throw new Exception("UserManagement tables must stay outside Risk");
            foreach (var source in File.ReadLines(Path.Combine(AppContext.BaseDirectory,"TableUsage.csv")).Skip(1))
            {
                var row = source.Split(',');
                if (list.ContainsKey(row[0]) != (row[2] == "Risk") || entities.ContainsKey(row[0]) || entities.ContainsKey("archive." + row[0]))
                    throw new Exception("Incorrect table ownership: " + row[0]);
            }
            foreach(var table in list.Values)
                if(!entities.TryGetValue(table,out var entity) || entity.FindPrimaryKey()?.Properties.Single().Name != "Id")
                    throw new Exception("Missing table or primary key: "+table);
            var relationships = entities.Values.SelectMany(e => e.GetForeignKeys()).ToArray();
            if (relationships.Length != 102 || relationships.Any(f => f.DependentToPrincipal == null ||
                f.PrincipalToDependent == null || f.DeleteBehavior != DeleteBehavior.NoAction))
                throw new Exception("Relationship mapping changed");
            foreach (var name in list.Values)
            {
                var entity = entities[name];
                if (!typeof(Epc.Domain.AuditableAggregateRootBase<int>).IsAssignableFrom(entity.ClrType) ||
                    entity.GetProperties().Any(p => p.Name.EndsWith("Fkey") || p.Name.EndsWith("Pkey")) ||
                    !typeof(RiskManagementCommandContext).GetProperties().Any(p => p.Name == name) ||
                    !typeof(RiskManagementQueryContext).GetProperties().Any(p => p.Name == name))
                    throw new Exception("Convention mismatch " + name);
            }
            var columns = File.ReadLines(Path.Combine(AppContext.BaseDirectory,"SchemaColumns.csv")).Skip(1)
                .Select(line=>line.Split(',')).ToArray();
            if (columns.Length != 451) throw new Exception("Column count changed");
            foreach(var c in columns)
            {
                var entity = entities[list[c[0]]];
                var expected = c[^2];
                var table = StoreObjectIdentifier.Table(entity.GetTableName()!,entity.GetSchema());
                if (entity.FindProperty(c[^3])?.GetColumnName(table)!=expected)
                    throw new Exception($"Unmapped field {c[0]}.{c[1]}");
            }
        }

        var versions=new WorkflowRoutes([
            new(2,"Venture",a.PositionGuid,false,[1,5,3,6,9,4]),
            new(3,"Venture",a.PositionGuid,true,[1,5,3,6,11,9,4])]);
        if (versions.Resolve("Venture",a.PositionGuid,null)?.Version!=3 ||
            versions.Resolve("Venture",a.PositionGuid,2)?.Version!=2 ||
            versions.Resolve("Venture",b.PositionGuid,2)!=null ||
            versions.Resolve("Venture",b.PositionGuid,null)?.Version!=1)
            throw new Exception("Invalid version selection");
        var header = new RiskHeader(a.UserGuid, a.PositionGuid) { PositionGuid = a.PositionGuid, Number = 100 };
        db.Add(header);
        await db.SaveChangesAsync();
        var detail = new RiskDetail(a.UserGuid, a.PositionGuid) { PositionGuid = a.PositionGuid, RiskHeaderId = header.Id, Description="نمونه" };
        db.Add(detail);
        await db.SaveChangesAsync();
        if(await query.RiskDetails.CountAsync()!=1 || await outside.RiskDetails.AnyAsync())
            throw new Exception("Incorrect position filter");
        detail.Description="ویرایش";
        await db.SaveChangesAsync();
        if(detail.Revision!=2) throw new Exception("Revision not incremented");

        other.Add(new RiskDetail(a.UserGuid, a.PositionGuid) {PositionGuid=b.PositionGuid,RiskHeaderId=header.Id});
        try { await other.SaveChangesAsync(); throw new Exception("Cross-position relationship accepted"); }
        catch (DbUpdateException ex) when(ex.InnerException is SqliteException {SqliteExtendedErrorCode:787}) { }
        other.ChangeTracker.Clear();
        other.Add(new RiskDetail(a.UserGuid, a.PositionGuid) {PositionGuid=a.PositionGuid});
        try { await other.SaveChangesAsync(); throw new Exception("Cross-position write accepted"); }
        catch (UnauthorizedAccessException) { }
        other.ChangeTracker.Clear();
        Console.WriteLine("Risk schema, external identity boundary and position constraints verified.");
    }
}
