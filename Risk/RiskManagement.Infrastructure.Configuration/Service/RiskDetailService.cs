using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskDetailAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskDetailService(RiskManagementQueryContext context) : IRiskDetailService
{
    public async Task<bool> IsValidAsync(RiskDetail item)
    {
        if (item.RiskHdrFkey is null) return false;
        if (item.Desc?.Length > 200) return false;
        if (item.ApproachListFkey?.Length > 100) return false;
        if (item.RiskHdrFkey != null && !await context.Set<Domain.RiskHeaderAgg.RiskHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHdrFkey)) return false;
        if (item.RiskTypeFkey != null && !await context.Set<Domain.RiskTypeAgg.RiskType>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeFkey)) return false;
        if (item.ConsequenceFkey != null && !await context.Set<Domain.ConsequenceAgg.Consequence>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceFkey)) return false;
        if (item.ProbabilityFkey != null && !await context.Set<Domain.ProbabilityAgg.Probability>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityFkey)) return false;
        return true;
    }
}
