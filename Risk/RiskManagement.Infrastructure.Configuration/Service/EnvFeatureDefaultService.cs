using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.EnvFeatureDefaultAgg;
using RiskManagement.Domain.EnvFeatureDefaultAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class EnvFeatureDefaultService() : IEnvFeatureDefaultService
{
    public Task<bool> IsValidAsync(EnvFeatureDefault item)
    {
        if (item.StartDate?.Length > 4) return Task.FromResult(false);
        if (item.EndDate?.Length > 4) return Task.FromResult(false);
        if (item.Series?.Length > 100) return Task.FromResult(false);
        if (item.Value == null && string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && string.IsNullOrWhiteSpace(item.Series)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
