using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.HdrStructureAgg;
using RiskManagement.Domain.HdrStructureAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class HdrStructureService() : IHdrStructureService
{
    public Task<bool> IsValidAsync(HdrStructure item)
    {
        if (item.Desc?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Desc)) return Task.FromResult(false);
        if (item.Seprator?.Length > 10) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
