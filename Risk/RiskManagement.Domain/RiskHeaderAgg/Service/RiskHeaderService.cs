using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.ProcessPeriodAgg;
using RiskManagement.Domain.RiskAssessmentFormAgg;
namespace RiskManagement.Domain.RiskHeaderAgg.Service;

public class RiskHeaderService(IProcessStepRepository processStepRepository, IProcessPeriodRepository processPeriodRepository, IRiskAssessmentFormRepository riskAssessmentFormRepository, IRiskHeaderRepository riskHeaderRepository, IUserManagement users) : IRiskHeaderService
{
    public async Task<bool> IsValidAsync(RiskHeader item, int exceptId = 0)
    {
        if (item.UnitGuid == null) return false;
        if (item.Date?.Length > 10) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.ProcessStepId != null && !await processStepRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessStepId)) return false;
        if (item.ProcessPeriodId != null && !await processPeriodRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ProcessPeriodId)) return false;
        if (item.RiskAssessmentFormId != null && !await riskAssessmentFormRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskAssessmentFormId)) return false;
        return !await riskHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.UnitGuid == item.UnitGuid && x.Date == item.Date);
    }
}
