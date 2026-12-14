using RiskManagement.Domain.RiskAssessmentFormAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.RiskTypeAgg;
namespace RiskManagement.Domain.RiskRecordAgg.Service;

public class RiskRecordService(IRiskAssessmentFormRepository riskAssessmentFormRepository, IInternalRiskTypeRepository internalRiskTypeRepository, IRiskTypeRepository riskTypeRepository, IUserManagement users) : IRiskRecordService
{
    public async Task<bool> IsValidAsync(RiskRecord item)
    {
        if (item.Date?.Length > 10) return false;
        if (item.GroupDescription?.Length > 200) return false;
        if (item.Description?.Length > 500) return false;
        if (item.FirstConsequence?.Length > 200) return false;
        if (item.SecondConsequence?.Length > 200) return false;
        if (item.ThirdConsequence?.Length > 200) return false;
        if (item.UnitGuid is Guid unit && !(await users.Units(default)).Any(x => x.Guid == unit)) return false;
        if (item.RiskAssessmentFormId == null && string.IsNullOrWhiteSpace(item.Date) && item.ProcessType == null && string.IsNullOrWhiteSpace(item.GroupDescription) && string.IsNullOrWhiteSpace(item.Description) && string.IsNullOrWhiteSpace(item.FirstConsequence) && string.IsNullOrWhiteSpace(item.SecondConsequence) && string.IsNullOrWhiteSpace(item.ThirdConsequence) && string.IsNullOrWhiteSpace(item.Comment) && item.TimeRisk == null && item.LocationType == null && item.Identity == null && item.InternalRiskTypeId == null && item.RiskTypeId == null && item.UnitGuid == null) return false;
        if (item.RiskAssessmentFormId != null && !await riskAssessmentFormRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskAssessmentFormId)) return false;
        if (item.InternalRiskTypeId != null && !await internalRiskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.InternalRiskTypeId)) return false;
        if (item.RiskTypeId != null && !await riskTypeRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskTypeId)) return false;
        return true;
    }
}
