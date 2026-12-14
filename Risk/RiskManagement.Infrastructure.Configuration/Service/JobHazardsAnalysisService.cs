using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.JobHazardsAnalysisAgg;
using RiskManagement.Domain.JobHazardsAnalysisAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class JobHazardsAnalysisService(RiskManagementQueryContext context) : IJobHazardsAnalysisService
{
    public async Task<bool> IsValidAsync(JobHazardsAnalysis item)
    {
        if (item.JobHazardsHdrId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.JobHazardsHdrId != null && !await context.Set<Domain.JobHazardsHeaderAgg.JobHazardsHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardsHdrId)) return false;
        if (item.TblProbabilityId != null && !await context.Set<Domain.VentureProbabilityAgg.VentureProbability>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.TblProbabilityId)) return false;
        if (item.IntensityId != null && !await context.Set<Domain.IntensityAgg.Intensity>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IntensityId)) return false;
        if (item.JobHazardsPeriodId != null && !await context.Set<Domain.JobHazardsPeriodAgg.JobHazardsPeriod>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardsPeriodId)) return false;
        return true;
    }
}
