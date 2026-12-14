using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskTypeInsideAgg;
using RiskManagement.Domain.RiskTypeInsideAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskTypeInsideService() : IRiskTypeInsideService
{
    public Task<bool> IsValidAsync(RiskTypeInside item)
    {
        if (item.Desc?.Length > 50) return Task.FromResult(false);
        if (item.RiskGroupName?.Length > 40) return Task.FromResult(false);
        if (item.Comment1?.Length > 1000) return Task.FromResult(false);
        if (item.Comment2?.Length > 1000) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Desc) && item.Type == null && string.IsNullOrWhiteSpace(item.RiskGroupName) && string.IsNullOrWhiteSpace(item.Comment1) && string.IsNullOrWhiteSpace(item.Comment2)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
