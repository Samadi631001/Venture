using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.CompatibilityAgg;
using RiskManagement.Domain.CompatibilityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class CompatibilityService(RiskManagementQueryContext context) : ICompatibilityService
{
    public async Task<bool> IsValidAsync(Compatibility item)
    {
        if (item.CompatibilityDesc?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.CompatibilityDesc)) return false;
        if (item.VentureColumnNameId != null && !await context.Set<Domain.VentureColumnNameAgg.VentureColumnName>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnNameId)) return false;
        return true;
    }
}
