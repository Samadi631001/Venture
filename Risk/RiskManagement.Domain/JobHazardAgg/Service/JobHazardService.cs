using RiskManagement.Domain.HazardTypeAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.JobHazardPeriodAgg;
namespace RiskManagement.Domain.JobHazardAgg.Service;

public class JobHazardService(IHazardTypeRepository hazardTypeRepository, IProcessPeriodRepository processPeriodRepository, IProcessStepRepository processStepRepository, IJobHazardPeriodRepository jobHazardPeriodRepository, IUserManagement users) : IJobHazardService
{
    public async Task<bool> IsValidAsync(JobHazard item)
    {
        if (item.CreationDate?.Length > 10) return false;
        if (item.Title?.Length > 500) return false;
        if (item.FormDate?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (string.IsNullOrWhiteSpace(item.CreationDate) && string.IsNullOrWhiteSpace(item.Title) && item.HazardTypeId == null && item.FormNumber == null && string.IsNullOrWhiteSpace(item.FormDate) && item.ProcessPeriodId == null && item.ProcessStepId == null && item.NormalType == null && item.SendType == null && item.JobHazardPeriodId == null && item.UnitGuid == null) return false;
        if (item.HazardTypeId != null && !await hazardTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.HazardTypeId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.JobHazardPeriodId != null && !await jobHazardPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.JobHazardPeriodId)) return false;
        return true;
    }
}
