using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.StrategyAgg;
using RiskManagement.Domain.StrategyAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class StrategyService() : IStrategyService
{
    public Task<bool> IsValidAsync(Strategy item)
    {
        if (item.LatinName?.Length > 4) return Task.FromResult(false);
        if (item.Title?.Length > 70) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
