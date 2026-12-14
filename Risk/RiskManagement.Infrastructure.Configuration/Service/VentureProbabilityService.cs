using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.VentureProbabilityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureProbabilityService(RiskManagementQueryContext context) : IVentureProbabilityService
{
    public async Task<bool> IsValidAsync(VentureProbability item)
    {
        if (item.ProbabilityDesc?.Length > 100) return false;
        if (string.IsNullOrWhiteSpace(item.ProbabilityDesc)) return false;
        if (item.VentureColumnNameId != null && !await context.Set<Domain.VentureColumnNameAgg.VentureColumnName>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureColumnNameId)) return false;
        return true;
    }
}
