namespace RiskManagement.Domain.StrategyImpactItemAgg.Service;

public class StrategyImpactItemService : IStrategyImpactItemService
{
    public Task<bool> IsValidAsync(StrategyImpactItem item)
    {
        if (item.Title?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
