using RiskManagement.Domain.EnvironmentalAssessmentAgg;
using RiskManagement.Domain.EnvironmentalActivityAgg;
namespace RiskManagement.Domain.EnvironmentalAssessmentDetailAgg.Service;

public class EnvironmentalAssessmentDetailService(IEnvironmentalAssessmentRepository environmentalAssessmentRepository, IEnvironmentalActivityRepository environmentalActivityRepository) : IEnvironmentalAssessmentDetailService
{
    public async Task<bool> IsValidAsync(EnvironmentalAssessmentDetail item)
    {
        if (item.EnvironmentalAssessmentId is null) return false;
        if (item.DangerType?.Length > 50) return false;
        if (item.EnvironmentalAssessmentId != null && !await environmentalAssessmentRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalAssessmentId)) return false;
        if (item.EnvironmentalActivityId != null && !await environmentalActivityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalActivityId)) return false;
        return true;
    }
}
