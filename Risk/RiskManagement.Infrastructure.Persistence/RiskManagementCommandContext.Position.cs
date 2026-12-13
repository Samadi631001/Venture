using Microsoft.EntityFrameworkCore;

namespace RiskManagement;

public sealed partial class RiskManagementCommandContext
{
    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ValidateScope();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ValidateScope();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private void ValidateScope()
    {
        foreach (var entry in ChangeTracker.Entries().Where(e =>
            e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted))
        {
            if (entry.Entity is IArchiveRecord)
                throw new InvalidOperationException("Archive tables are not an application write target.");
            if (entry.Entity is not IPositionRecord record) continue;
            if (CurrentPosition == Guid.Empty) throw new UnauthorizedAccessException();
            if (entry.State == EntityState.Added)
            {
                if (record.PositionGuid != Guid.Empty && record.PositionGuid != CurrentPosition)
                    throw new UnauthorizedAccessException();
                record.PositionGuid = CurrentPosition;
                record.Revision = 1;
                continue;
            }
            if (record.PositionGuid != CurrentPosition ||
                (Guid)entry.OriginalValues[nameof(record.PositionGuid)]! != CurrentPosition)
                throw new UnauthorizedAccessException();
            if (entry.State == EntityState.Modified)
                record.Revision = checked((long)entry.OriginalValues[nameof(record.Revision)]! + 1);
        }
    }
}
