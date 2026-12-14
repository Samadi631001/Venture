using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.HazardTypeAgg;
using RiskManagement.Domain.HazardTypeAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class HazardTypeService() : IHazardTypeService
{
    public Task<bool> IsValidAsync(HazardType item)
    {
        if (item.Title?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
