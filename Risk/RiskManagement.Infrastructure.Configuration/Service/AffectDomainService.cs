using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.AffectDomainAgg;
using RiskManagement.Domain.AffectDomainAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class AffectDomainService() : IAffectDomainService
{
    public Task<bool> IsValidAsync(AffectDomain item)
    {
        if (item.Title?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
