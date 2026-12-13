using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.Data.Sqlite;
using RiskManagement;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.LegacyAccountAgg;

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
        if (list.Count != 99) throw new Exception("Table count changed");
        foreach (var model in new[] { db.Model, query.Model })
        {
            var entities = model.GetEntityTypes().ToDictionary(e=>e.GetSchemaQualifiedTableName()!);
            foreach(var table in list.Values)
                if(!entities.TryGetValue(table,out var entity) || entity.FindPrimaryKey() is null)
                    throw new Exception("Missing table or primary key: "+table);
            var columns = File.ReadLines(Path.Combine(AppContext.BaseDirectory,"SchemaColumns.csv")).Skip(1)
                .Select(line=>line.Split(',')).ToArray();
            if (columns.Length != 633) throw new Exception("Column count changed");
            foreach(var c in columns)
            {
                var entity = entities[list[c[0]]];
                if (c[0]=="SYSTEM21" && c[1]=="Pass")
                {
                    if(entity.FindProperty("Pass")!=null) throw new Exception("Credential mapped");
                    continue;
                }
                var expected = c[^2];
                var table = StoreObjectIdentifier.Table(entity.GetTableName()!,entity.GetSchema());
                if (entity.FindProperty(c[^3])?.GetColumnName(table)!=expected)
                    throw new Exception($"Unmapped field {c[0]}.{c[1]}");
            }
        }

        var header = new RiskHeader { PositionGuid = a.PositionGuid, No = 100 };
        db.Add(header);
        await db.SaveChangesAsync();
        var detail = new RiskDetail { PositionGuid = a.PositionGuid, RiskHdrFkey = header.Id, Desc="نمونه" };
        db.Add(detail);
        await db.SaveChangesAsync();
        if(await query.RiskDetailRows.CountAsync()!=1 || await outside.RiskDetailRows.AnyAsync())
            throw new Exception("Incorrect position filter");
        detail.Desc="ویرایش";
        await db.SaveChangesAsync();
        if(detail.Revision!=2) throw new Exception("Revision not incremented");

        other.Add(new RiskDetail {PositionGuid=b.PositionGuid,RiskHdrFkey=header.Id});
        try { await other.SaveChangesAsync(); throw new Exception("Cross-position relationship accepted"); }
        catch (DbUpdateException ex) when(ex.InnerException is SqliteException {SqliteExtendedErrorCode:787}) { }
        other.ChangeTracker.Clear();
        other.Add(new RiskDetail {PositionGuid=a.PositionGuid});
        try { await other.SaveChangesAsync(); throw new Exception("Cross-position write accepted"); }
        catch (UnauthorizedAccessException) { }
        other.ChangeTracker.Clear();
        other.Add(new LegacyAccount {UserName="example"});
        try { await other.SaveChangesAsync(); throw new Exception("Archive write accepted"); }
        catch (InvalidOperationException ex) when(ex.Message.StartsWith("Archive tables")) { }
        Console.WriteLine("99 source tables, 633 column decisions and position constraints verified.");
    }
}
