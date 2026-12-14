using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RelationPersVentureAgg;
using RiskManagement.Domain.RelationPersVentureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RelationPersVentureService(RiskManagementQueryContext context) : IRelationPersVentureService
{
    public async Task<bool> IsValidAsync(RelationPersVenture item)
    {
        return !await context.RelationPersVentureRows.AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id != item.Id);
    }
}
