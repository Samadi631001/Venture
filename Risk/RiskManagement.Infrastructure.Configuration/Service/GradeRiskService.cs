using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.GradeRiskAgg;
using RiskManagement.Domain.GradeRiskAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class GradeRiskService(RiskManagementQueryContext context) : IGradeRiskService
{
    public async Task<bool> IsValidAsync(GradeRisk item)
    {
        if (item.ProbabilityFkey is null) return false;
        if (item.ForceRiskFkey is null) return false;
        if (item.ConsequenceFkey is null) return false;
        if (item.ProbabilityFkey != null && !await context.Set<Domain.ProbabilityAgg.Probability>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityFkey)) return false;
        if (item.ForceRiskFkey != null && !await context.Set<Domain.ForceRiskAgg.ForceRisk>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ForceRiskFkey)) return false;
        if (item.ConsequenceFkey != null && !await context.Set<Domain.ConsequenceAgg.Consequence>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceFkey)) return false;
        return !await context.GradeRiskRows.AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id != item.Id && x.ProbabilityFkey == item.ProbabilityFkey && x.ConsequenceFkey == item.ConsequenceFkey);
    }
}
