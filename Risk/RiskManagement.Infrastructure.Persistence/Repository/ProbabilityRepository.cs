using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class ProbabilityRepository(RiskManagementCommandContext db) : IProbabilityRepository
{
    public async Task<int?> Save(Guid position, Probability item, CancellationToken ct)
    {
        if (position == Guid.Empty) throw new ArgumentException();
        ProbabilityEntity row;
        if (item.Id == 0)
        {
            row = new() { PositionGuid = position };
            db.Probabilities.Add(row);
        }
        else
        {
            var current = await db.Probabilities.SingleOrDefaultAsync(x =>
                x.Id == item.Id && x.PositionGuid == position && x.Revision == item.Revision, ct);
            if (current is null || current.Revision != item.Revision) return null;
            row = current;
            row.Revision++;
        }
        row.Title = item.Title;
        row.Abbreviation = item.Abbreviation;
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
        var row = await db.Probabilities.SingleOrDefaultAsync(x => x.Id == id &&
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
