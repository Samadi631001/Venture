using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.StraImpactItemAgg;
using RiskManagement.Domain.StraImpactItemAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class StraImpactItemService() : IStraImpactItemService
{
    public Task<bool> IsValidAsync(StraImpactItem item)
    {
        if (item.Title?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
