using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.DuranceAgg;
using RiskManagement.Domain.DuranceAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class DuranceService() : IDuranceService
{
    public Task<bool> IsValidAsync(Durance item)
    {
        if (item.DuranceDesc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.DuranceDesc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
