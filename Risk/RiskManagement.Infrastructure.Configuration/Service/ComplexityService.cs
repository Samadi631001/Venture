using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ComplexityAgg;
using RiskManagement.Domain.ComplexityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ComplexityService() : IComplexityService
{
    public Task<bool> IsValidAsync(Complexity item)
    {
        if (item.ComplexityDesc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ComplexityDesc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
