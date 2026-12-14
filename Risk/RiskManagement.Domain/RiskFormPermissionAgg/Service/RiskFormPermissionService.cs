using RiskManagement.Domain.RiskAssessmentFormAgg;
namespace RiskManagement.Domain.RiskFormPermissionAgg.Service;

public class RiskFormPermissionService(IRiskAssessmentFormRepository riskAssessmentFormRepository, IRiskFormPermissionRepository riskFormPermissionRepository) : IRiskFormPermissionService
{
    public async Task<bool> IsValidAsync(RiskFormPermission item, int exceptId = 0)
    {
        if (item.RiskAssessmentFormId is null) return false;
        if (item.RiskAssessmentFormId != null && !await riskAssessmentFormRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskAssessmentFormId)) return false;
        return !await riskFormPermissionRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id != exceptId && x.RiskAssessmentFormId == item.RiskAssessmentFormId);
    }
}
