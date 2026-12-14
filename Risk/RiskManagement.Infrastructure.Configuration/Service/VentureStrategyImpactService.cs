using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureStrategyImpactAgg;
using RiskManagement.Domain.VentureStrategyImpactAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureStrategyImpactService(RiskManagementQueryContext context) : IVentureStrategyImpactService
{
    public async Task<bool> IsValidAsync(VentureStrategyImpact item)
    {
        if (item.VentureId is null) return false;
        if (item.StrategyId is null) return false;
        if (item.ImpactItemId is null) return false;
        if (item.VentureId != null && !await context.Set<Domain.VentureAgg.Venture>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.StrategyId != null && !await context.Set<Domain.StrategyAgg.Strategy>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.StrategyId)) return false;
        if (item.ImpactItemId != null && !await context.Set<Domain.StraImpactItemAgg.StraImpactItem>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ImpactItemId)) return false;
        return true;
    }
}
