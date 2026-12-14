using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.ForceRiskAgg;
using RiskManagement.Domain.ForceRiskAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ForceRiskService(RiskManagementQueryContext context) : IForceRiskService
{
    public async Task<bool> IsValidAsync(ForceRisk item)
    {
        if (item.Desc?.Length > 50) return false;
        if (string.IsNullOrWhiteSpace(item.Desc)) return false;
        if (string.IsNullOrWhiteSpace(item.Abbreviation) || item.Abbreviation.Length > 2 || item.ApproachFkey == null) return false;
        if (item.ApproachFkey != null && !await context.Set<Domain.ApproachAgg.Approach>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ApproachFkey)) return false;
        return !await context.ForceRiskRows.AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id != item.Id && x.Abbreviation == item.Abbreviation);
    }
}
