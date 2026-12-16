using Microsoft.EntityFrameworkCore;

namespace DelphiTransfer;

// Read-only projections for the optional mapping assistant. No login or credential fields.
internal sealed class LegacyDirectory(DbContextOptions<LegacyDirectory> options) : DbContext(options)
{
    internal sealed record Person(int PK_ID,int? PersonelNo);
    internal sealed record Office(int PK_OfficeID,string? OfficeName);
    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Person>().HasNoKey().ToTable("Tbl_Personel","dbo",t=>t.ExcludeFromMigrations());
        b.Entity<Office>().HasNoKey().ToTable("Tbl_Office","dbo",t=>t.ExcludeFromMigrations());
    }
}

internal sealed class DirectoryLookup(DbContextOptions<DirectoryLookup> options) : DbContext(options)
{
    internal sealed record Person(int Id,Guid Guid,string? PersonnelCode);
    internal sealed record Unit(Guid Guid,string? Title);
    internal sealed record Position(int Id,Guid Guid,int IsActive,bool IsRemoved,int IsLocked);
    internal sealed record Assignment(int? UserId,int? PositionId);

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Person>().HasNoKey().ToTable("Users","dbo",t=>t.ExcludeFromMigrations());
        b.Entity<Unit>().HasNoKey().ToTable("Units","dbo",t=>t.ExcludeFromMigrations());
        b.Entity<Position>().HasNoKey().ToTable("Positions","dbo",t=>t.ExcludeFromMigrations());
        b.Entity<Assignment>().HasNoKey().ToTable("UserPositions","dbo",t=>t.ExcludeFromMigrations());
    }

    public IQueryable<Assignment> Links() =>
        from a in Set<Assignment>() join p in Set<Position>() on a.PositionId equals p.Id
        where p.IsActive==1 && !p.IsRemoved && (p.IsLocked==0 || p.IsLocked==3) && a.UserId!=null select a;

    public async Task Suggest(LegacyDirectory source, Mapping map)
    {
        var people=(await source.Set<LegacyDirectory.Person>().ToListAsync()).Where(x=>x.PersonelNo>0)
            .GroupBy(x=>x.PersonelNo).Where(g=>g.Count()==1).Select(g=>g.Single());
        var users=(await Set<Person>().ToListAsync()).Where(x=>!string.IsNullOrWhiteSpace(x.PersonnelCode))
            .ToLookup(x=>x.PersonnelCode!.Trim());
        var positions=await Set<Position>().ToDictionaryAsync(x=>x.Id,x=>x.Guid);
        var links=(await Links().ToListAsync()).ToLookup(x=>x.UserId);
        foreach(var old in people)
        {
            var matches=users[old.PersonelNo!.Value.ToString()].ToArray();
            if(matches.Length!=1) continue;
            var user=matches[0];
            Offer($"Users/Personeli_Fkey/{old.PK_ID}",user.Guid);
            var ids=links[user.Id].Select(x=>x.PositionId!.Value).Distinct().ToArray();
            if(ids.Length==1) Offer($"Positions/Personeli_Fkey/{old.PK_ID}",positions[ids[0]]);
        }
        var offices=(await source.Set<LegacyDirectory.Office>().ToListAsync())
            .Where(x=>!string.IsNullOrWhiteSpace(x.OfficeName)).GroupBy(x=>x.OfficeName!.Trim());
        var units=(await Set<Unit>().ToListAsync()).ToLookup(x=>x.Title?.Trim());
        foreach(var group in offices)
        {
            if(group.Count()!=1 || units[group.Key].Count()!=1) continue;
            var guid=units[group.Key].Single().Guid;
            Offer($"Units/Office_Fkey/{group.Single().PK_OfficeID}",guid);
            Offer($"Units/MainPursuer/{group.Single().PK_OfficeID}",guid);
        }
        void Offer(string key,Guid value)
        {
            if(map.References.ContainsKey(key)) map.References[key]=value;
        }
    }
}
