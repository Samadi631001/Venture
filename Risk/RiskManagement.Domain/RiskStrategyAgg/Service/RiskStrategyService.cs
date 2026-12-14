namespace RiskManagement.Domain.RiskStrategyAgg.Service;

public class RiskStrategyService : IRiskStrategyService
{
    public Task<bool> IsValidAsync(RiskStrategy item)
    {
        if (item.LatinName?.Length > 4) return Task.FromResult(false);
        if (item.Title?.Length > 70) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
