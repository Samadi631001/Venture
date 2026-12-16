using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using DelphiTransfer;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RiskManagement.Infrastructure.Persistence;

var json=new JsonSerializerOptions
{
    WriteIndented=true, UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,
    AllowDuplicateProperties=false
};
try
{
    if(args is ["self-test"]) { SelfTest.Run(); return 0; }
    if(args.Length!=2 || args[0] is not ("scan" or "suggest" or "check" or "apply"))
        throw new ArgumentException("Usage: DelphiTransfer scan|suggest|check|apply mapping.json  OR  DelphiTransfer self-test");
    bool scan=args[0] is "scan" or "suggest";
    var path=Path.GetFullPath(args[1]);
    if(scan && File.Exists(path)) throw new IOException("Mapping already exists. Choose a new file.");
    var map=scan ? new Mapping() : JsonSerializer.Deserialize<Mapping>(await File.ReadAllTextAsync(path),json)
        ?? throw new InvalidDataException("Invalid mapping.");
    var legacy=Connection("Legacy");
    var destination=scan ? "Server=localhost;Database=Offline;Integrated Security=true" : Connection("Application");
    await using var db=new RiskManagementCommandContext(
        new DbContextOptionsBuilder<RiskManagementCommandContext>().UseSqlServer(destination).Options);
    Dictionary<string,HashSet<Guid>> people=[];
    if(!scan)
    {
        var users=Connection("UserManagement");
        if(new[]{legacy,users,destination}.Select(Identity).Distinct(StringComparer.OrdinalIgnoreCase).Count()!=3)
            throw new InvalidDataException("Use separate databases for Legacy, UserManagement and Application.");
        await using var um=new DirectoryDb(new DbContextOptionsBuilder<DirectoryDb>().UseSqlServer(users).Options);
        people=await um.Load();
        if (!people["Users"].Contains(map.ImportUser)||map.ImportUser==Guid.Empty)
            throw new InvalidDataException("Set ImportUser to a valid UserManagement user GUID.");
    }
    var plan=new Plan(db,map,people);
    await using var source=new SourceDb(new DbContextOptionsBuilder<SourceDb>()
        .UseSqlServer(legacy,o=>o.CommandTimeout(600)).Options);
    await using(var read=await source.Database.BeginTransactionAsync(IsolationLevel.Serializable))
    {
        foreach(var t in Table.All.Values)
        {
            int count=0;
            Console.Write(t.Source+" -> "+t.Destination+" ");
            await foreach(var row in source.Read(t).AsAsyncEnumerable())
            {
                if(scan) plan.Discover(t,row);
                else plan.Add(t,row);
                count++;
            }
            Console.WriteLine(count);
            if(scan) map.SourceCounts.Add(t.Source,count);
            else if(map.SourceCounts.GetValueOrDefault(t.Source,-1)!=count)
                throw new InvalidDataException("Source count changed. Review a new scan for "+t.Source);
        }
        await read.CommitAsync();
    }
    if(scan)
    {
        if(args[0]=="suggest")
        {
            await using var lookup=new DirectoryLookup(new DbContextOptionsBuilder<DirectoryLookup>()
                .UseSqlServer(Connection("UserManagement")).Options);
            await using var oldUsers=new LegacyDirectory(new DbContextOptionsBuilder<LegacyDirectory>()
                .UseSqlServer(legacy).Options);
            await lookup.Suggest(oldUsers,map);
            Console.WriteLine($"Proposed {map.References.Values.Count(x=>x!=Guid.Empty)} matches. Verify before use.");
        }
        await using var file=new FileStream(path,FileMode.CreateNew,FileAccess.Write);
        await JsonSerializer.SerializeAsync(file,map,json);
        Console.WriteLine($"Scan complete. {map.References.Count} references to map in {path}");
        return 0;
    }

    if(map.SourceCounts.Values.All(n=>n==0)) throw new InvalidDataException("Empty Delphi source.");
    plan.Resolve();
    foreach(var batch in plan.Ordered.Where(b=>b.Copies.Count>0))
        Console.WriteLine($"Additional position lookups {batch.Table.Source}: {batch.Copies.Count}");
    if(plan.ErrorCount>0)
    {
        foreach(var error in plan.Errors) Console.Error.WriteLine(error);
        throw new InvalidDataException($"{plan.ErrorCount} mapping errors. First 100 shown. Nothing written.");
    }
    await Destination.Run(db,plan,args[0]=="apply");
    return 0;
}
catch(Exception error)
{
    Console.Error.WriteLine($"STOPPED: {error.GetType().Name}: {error.Message}");
    return 1;
}

static string Connection(string key)
{
    var value=Environment.GetEnvironmentVariable("ConnectionStrings__"+key);
    if(string.IsNullOrWhiteSpace(value)) throw new InvalidDataException($"Missing ConnectionStrings__{key}");
    var builder=new SqlConnectionStringBuilder(value);
    if(string.IsNullOrWhiteSpace(builder.InitialCatalog) || string.IsNullOrWhiteSpace(builder.DataSource))
        throw new InvalidDataException($"Specify server and database for {key}");
    Console.WriteLine($"{key}: {builder.DataSource} / {builder.InitialCatalog}");
    return value;
}

static string Identity(string value)
{
    var connection=new SqlConnectionStringBuilder(value);
    return connection.DataSource+"/"+connection.InitialCatalog;
}
