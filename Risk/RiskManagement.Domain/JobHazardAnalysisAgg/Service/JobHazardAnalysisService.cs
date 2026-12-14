using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.VentureProbabilityAgg;
using RiskManagement.Domain.IntensityAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
namespace RiskManagement.Domain.JobHazardAnalysisAgg.Service;

public class JobHazardAnalysisService(IJobHazardRepository jobHazardRepository, IVentureProbabilityRepository ventureProbabilityRepository, IIntensityRepository intensityRepository, IJobHazardPeriodRepository jobHazardPeriodRepository) : IJobHazardAnalysisService
{
    public async Task<bool> IsValidAsync(JobHazardAnalysis item)
    {
        if (item.JobHazardId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.JobHazardId != null && !await jobHazardRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardId)) return false;
        if (item.VentureProbabilityId != null && !await ventureProbabilityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.VentureProbabilityId)) return false;
        if (item.IntensityId != null && !await intensityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.IntensityId)) return false;
        if (item.JobHazardPeriodId != null && !await jobHazardPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardPeriodId)) return false;
        return true;
    }
}
