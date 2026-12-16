using Microsoft.EntityFrameworkCore;
using System.Reflection;
using Row = System.Collections.Generic.Dictionary<string, object>;

namespace DelphiTransfer;

internal record Column(string Name, string SqlType, string Property, string Reference)
{
    public bool External => Reference.StartsWith("UserManagement");
    public bool Key => Property is "Id" or "LegacyId";
    public Type ClrType => SqlType switch
    {
        "int" => typeof(int?), "smallint" => typeof(short?), "tinyint" => typeof(byte?),
        "float" => typeof(double?), "bit" => typeof(bool?), _ => typeof(string)
    };

    public string Directory => Property switch
    {
        "CreatedBy" => "Users",
        "UnitGuid" or "LeadUnitGuid" => "Units",
        _ => "Positions"
    };

    public string Mapping(string table, object? value, int id)
    {
        // IDs from distinct Delphi namespaces must never be assumed interchangeable.
        string field = Name switch
        {
            "Personeli_GetId" or "Personeli_GiveId" or "PersonelExecute_Fkey" => "Personeli_Fkey",
            "TblOffice_Fkey" or "OfficeId" => "Office_Fkey",
            _ => Name
        };
        return value is null ? $"{Directory}/{table}/{Name}/row/{id}" : $"{Directory}/{field}/{value}";
    }
}

internal record Table(string Source, string Destination, Column[] Columns)
{
    public Column Key => Columns.Single(c => c.Key);
    public int Id(Row row) => row[Key.Name] is int n ? n : throw new InvalidDataException($"{Source}: missing key");
    public static readonly Dictionary<string,Table> All = Load();

    private static string[][] Csv(string file)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var name = assembly.GetManifestResourceNames().Single(n => n.EndsWith("." + file));
        using var reader = new StreamReader(assembly.GetManifestResourceStream(name)!);
        return reader.ReadToEnd().Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Skip(1).Select(line => line.TrimEnd('\r').Split(',')).ToArray();
    }

    private static Dictionary<string,Table> Load()
    {
        var cols = Csv("SchemaColumns.csv");
        var result = new Dictionary<string,Table>();
        foreach (var r in Csv("SchemaTables.csv"))
        {
            var columns = cols.Where(c => c[0] == r[0]).Select(c => new Column(c[1],c[2],c[3],c[5])).ToArray();
            if (columns.Length != int.Parse(r[3]) || columns.Count(c => c.Key) != 1)
                throw new InvalidDataException(r[0]);
            result.Add(r[0], new Table(r[0], r[1], columns));
        }
        return result;
    }
}

internal sealed class SourceDb(DbContextOptions<SourceDb> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        foreach (var table in Table.All.Values)
        {
            var entity = builder.SharedTypeEntity<Row>(table.Source);
            entity.HasNoKey().ToTable(table.Source, "dbo", t => t.ExcludeFromMigrations());
            foreach (var column in table.Columns)
                entity.IndexerProperty(column.ClrType, column.Name).HasColumnType(column.SqlType).IsRequired(false);
        }
    }

    public IQueryable<Row> Read(Table table) => Set<Row>(table.Source).AsNoTracking();
}

internal sealed class DirectoryDb(DbContextOptions<DirectoryDb> options) : DbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        foreach (var table in new[] {"Users","Positions","Units"})
        {
            var entity = builder.SharedTypeEntity<Row>(table);
            entity.HasNoKey().ToTable(table,"dbo", t => t.ExcludeFromMigrations());
            entity.IndexerProperty<Guid>("Guid");
        }
    }

    public async Task<Dictionary<string,HashSet<Guid>>> Load()
    {
        var result = new Dictionary<string,HashSet<Guid>>();
        foreach (var table in new[] {"Users","Positions","Units"})
            result[table] = await Set<Row>(table).Select(r => EF.Property<Guid>(r,"Guid")).ToHashSetAsync();
        return result;
    }
}
