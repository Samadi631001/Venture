using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskAnalysisService(RiskManagementQueryContext context) : IRiskAnalysisService
{
    public async Task<bool> IsValidAsync(RiskAnalysis item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.No?.Length > 10) return false;
        if (item.RiskMainFkey is null) return false;
        if (item.ApproachListFkey?.Length > 100) return false;
        if (item.RiskMainFkey != null && !await context.Set<Domain.RiskMainAgg.RiskMain>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskMainFkey)) return false;
        if (item.ConsequenceFkey != null && !await context.Set<Domain.ConsequenceAgg.Consequence>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ConsequenceFkey)) return false;
        if (item.ProbabilityFkey != null && !await context.Set<Domain.ProbabilityAgg.Probability>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProbabilityFkey)) return false;
        if (item.FlwProcessBoxFkey != null && !await context.Set<Domain.FlwProcessBoxAgg.FlwProcessBox>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.FlwProcessBoxFkey)) return false;
        if (item.ProcessDorehHdrFkey != null && !await context.Set<Domain.ProcessDorehHdrAgg.ProcessDorehHdr>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessDorehHdrFkey)) return false;
        return true;
    }
}
