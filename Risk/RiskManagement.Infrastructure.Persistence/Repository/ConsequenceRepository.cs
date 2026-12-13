using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class ConsequenceRepository(RiskManagementCommandContext db) : IConsequenceRepository
{
    public async Task<int?> Save(Guid position, Consequence item, CancellationToken ct)
    {
        if (position == Guid.Empty) throw new ArgumentException();
        ConsequenceEntity row;
        if (item.Id == 0)
        {
            row = new() { PositionGuid = position };
            db.Consequences.Add(row);
        }
        else
        {
            var current = await db.Consequences.SingleOrDefaultAsync(x =>
                x.Id == item.Id && x.PositionGuid == position && x.Revision == item.Revision, ct);
            if (current is null || current.Revision != item.Revision) return null;
            row = current;
            row.Revision++;
        }
        row.Title = item.Title;
        row.Number = item.Number ?? throw new ArgumentException();
        row.LatinDesc = item.LatinDesc;
        row.Comment = item.Comment;
        try { await db.SaveChangesAsync(ct); return row.Id; }
        catch (DbUpdateException ex) when (WriteConflict.IsExpected(ex))
        {
            db.Entry(row).State = EntityState.Detached;
            return null;
        }
    }

    public async Task<bool> Remove(Guid position, int id, long revision, CancellationToken ct)
    {
        if (position == Guid.Empty) return false;
        var row = await db.Consequences.SingleOrDefaultAsync(x => x.Id == id &&
            x.PositionGuid == position && x.Revision == revision && !x.HasLegacyReferences, ct);
        if (row is null || row.Revision != revision || row.HasLegacyReferences) return false;
        db.Remove(row);
        try { await db.SaveChangesAsync(ct); return true; }
        catch (DbUpdateException ex) when (WriteConflict.IsExpected(ex))
        {
            db.Entry(row).State = EntityState.Detached;
            return false;
        }
    }
}
