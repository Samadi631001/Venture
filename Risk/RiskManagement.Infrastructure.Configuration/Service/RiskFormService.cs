using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskFormAgg;
using RiskManagement.Domain.RiskFormAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskFormService() : IRiskFormService
{
    public Task<bool> IsValidAsync(RiskForm item)
    {
        if (item.Name?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Name)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
