using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RelationOfficeVentureAgg;
using RiskManagement.Domain.RelationOfficeVentureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RelationOfficeVentureService(RiskManagementQueryContext context, IUserManagement users) : IRelationOfficeVentureService
{
    public async Task<bool> IsValidAsync(RelationOfficeVenture item)
    {
        if (item.RelationPersVentureFkey is null) return false;
        if (item.UnitGuid is null) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.RelationPersVentureFkey != null && !await context.Set<Domain.RelationPersVentureAgg.RelationPersVenture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RelationPersVentureFkey)) return false;
        return !await context.RelationOfficeVentureRows.AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id != item.Id && x.RelationPersVentureFkey == item.RelationPersVentureFkey && x.UnitGuid == item.UnitGuid);
    }
}
