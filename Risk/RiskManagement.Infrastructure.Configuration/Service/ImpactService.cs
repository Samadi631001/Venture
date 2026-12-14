using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ImpactAgg;
using RiskManagement.Domain.ImpactAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ImpactService() : IImpactService
{
    public Task<bool> IsValidAsync(Impact item)
    {
        if (item.Desc?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Desc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
