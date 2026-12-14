using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ImediacyAgg;
using RiskManagement.Domain.ImediacyAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ImediacyService() : IImediacyService
{
    public Task<bool> IsValidAsync(Imediacy item)
    {
        if (item.ImediacyDesc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ImediacyDesc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
