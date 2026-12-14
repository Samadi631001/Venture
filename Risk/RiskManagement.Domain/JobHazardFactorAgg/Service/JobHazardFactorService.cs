using RiskManagement.Domain.JobHazardAgg;
namespace RiskManagement.Domain.JobHazardFactorAgg.Service;

public class JobHazardFactorService(IJobHazardRepository jobHazardRepository) : IJobHazardFactorService
{
    public async Task<bool> IsValidAsync(JobHazardFactor item)
    {
        if (item.Title?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Title)) return false;
        if (item.JobHazardId is null) return false;
        if (item.CreationDate?.Length > 10) return false;
        if (item.JobHazardId != null && !await jobHazardRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardId)) return false;
        return true;
    }
}
