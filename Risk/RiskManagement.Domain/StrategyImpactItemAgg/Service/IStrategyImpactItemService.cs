namespace RiskManagement.Domain.StrategyImpactItemAgg.Service;
public interface IStrategyImpactItemService
{
    Task<bool> IsValidAsync(StrategyImpactItem item);
}
