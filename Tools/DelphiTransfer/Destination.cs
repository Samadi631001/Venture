using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Storage;
using RiskManagement.Infrastructure.Persistence;

namespace DelphiTransfer;

internal static class Destination
{
    private static async Task Inspect<T>(RiskManagementCommandContext db, Batch batch, bool verify) where T:class
    {
        var rows=db.Set<T>().IgnoreQueryFilters().AsNoTracking();
        if(!verify)
        {
            // Project every column even for empty tables, catching schema drift before writing.
            if((await rows.Take(1).ToListAsync()).Count!=0)
                throw new InvalidDataException("Destination is not empty: "+batch.Table.Destination);
            return;
        }
        var props=batch.Entity.GetProperties().ToArray();
        var expected=batch.Rows.ToDictionary(r=>(int)r["Id"]);
        await foreach(var saved in rows.AsAsyncEnumerable())
        {
            var entry=db.Entry(saved);
            var id=(int)entry.Property("Id").CurrentValue!;
            if(!expected.Remove(id,out var row))
                throw new InvalidDataException($"Unexpected key in {batch.Table.Destination}: {id}");
            foreach(var p in props)
            {
                var value=entry.Property(p.Name).CurrentValue;
                var original=row.GetValueOrDefault(p.Name);
                if(p.IsFixedLength()==true && value is string actual && original is string input &&
                    actual.TrimEnd(' ')==input.TrimEnd(' ')) continue;
                if(!Equals(value,original))
                    throw new InvalidDataException($"Read-back mismatch: {batch.Table.Destination}/{id}.{p.Name}");
            }
        }
        if(expected.Count>0) throw new InvalidDataException("Missing rows: "+batch.Table.Destination);
    }

    internal static Task InspectRows(RiskManagementCommandContext db, Batch batch, bool verify) =>
        (Task)typeof(Destination).GetMethod(nameof(Inspect),BindingFlags.Static | BindingFlags.NonPublic)!
            .MakeGenericMethod(batch.Entity.ClrType).Invoke(null,[db,batch,verify])!;

    internal static DataTable Buffer(Batch batch)
    {
        var entity=batch.Entity;
        var store=StoreObjectIdentifier.Table(batch.Table.Destination,entity.GetSchema());
        var fields=entity.GetProperties().ToArray();
        var data=new DataTable(batch.Table.Destination);
        foreach(var p in fields)
        {
            var column=data.Columns.Add(p.GetColumnName(store)!,Nullable.GetUnderlyingType(p.ClrType)??p.ClrType);
            column.AllowDBNull=p.IsNullable;
            if(p.GetMaxLength() is int length && column.DataType==typeof(string)) column.MaxLength=length;
        }
        foreach(var row in batch.Rows)
            data.Rows.Add(fields.Select(p=>row.GetValueOrDefault(p.Name)??DBNull.Value).ToArray());
        return data;
    }

    internal static async Task Run(RiskManagementCommandContext db, Plan plan, bool apply)
    {
        if((await db.Database.GetPendingMigrationsAsync()).Any())
            throw new InvalidDataException("Apply pending EF migrations to the empty Risk database first.");
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        foreach(var batch in plan.Ordered)
            await InspectRows(db,batch,false);
        foreach(var batch in plan.Ordered)
        {
            using var data=Buffer(batch);
            if(!apply || data.Rows.Count==0) continue;
            Console.WriteLine($"Loading {batch.Table.Destination} ({data.Rows.Count})");
            // Preserve Delphi IDs, including references embedded in legacy lists. Never turn off constraints.
            using var bulk=new SqlBulkCopy((SqlConnection)db.Database.GetDbConnection(),
                SqlBulkCopyOptions.KeepIdentity | SqlBulkCopyOptions.KeepNulls |
                SqlBulkCopyOptions.CheckConstraints | SqlBulkCopyOptions.FireTriggers,
                (SqlTransaction)tx.GetDbTransaction())
            {
                DestinationTableName=$"[dbo].[{batch.Table.Destination}]",
                BatchSize=2000, BulkCopyTimeout=600
            };
            foreach(DataColumn c in data.Columns) bulk.ColumnMappings.Add(c.ColumnName,c.ColumnName);
            await bulk.WriteToServerAsync(data);
        }
        if(!apply)
        {
            await tx.RollbackAsync();
            Console.WriteLine("CHECK OK. No rows written.");
            return;
        }
        foreach(var batch in plan.Ordered)
            await InspectRows(db,batch,true);
        await tx.CommitAsync();
        Console.WriteLine("COMMITTED. Keys and values verified for all tables.");
    }
}
