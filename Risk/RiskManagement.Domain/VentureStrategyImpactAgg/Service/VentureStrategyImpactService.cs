using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.RiskStrategyAgg;
using RiskManagement.Domain.StrategyImpactItemAgg;
namespace RiskManagement.Domain.VentureStrategyImpactAgg.Service;

public class VentureStrategyImpactService(IVentureRepository ventureRepository, IRiskStrategyRepository riskStrategyRepository, IStrategyImpactItemRepository strategyImpactItemRepository) : IVentureStrategyImpactService
{
    public async Task<bool> IsValidAsync(VentureStrategyImpact item)
    {
        if (item.VentureId is null) return false;
        if (item.RiskStrategyId is null) return false;
        if (item.StrategyImpactItemId is null) return false;
        if (item.VentureId != null && !await ventureRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureId)) return false;
        if (item.RiskStrategyId != null && !await riskStrategyRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskStrategyId)) return false;
        if (item.StrategyImpactItemId != null && !await strategyImpactItemRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.StrategyImpactItemId)) return false;
        return true;
    }
}
