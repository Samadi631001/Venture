using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
namespace RiskManagement.Domain.EnvironmentalEffectLinkAgg.Service;

public class EnvironmentalEffectLinkService(IEnvironmentalAssessmentDetailRepository environmentalAssessmentDetailRepository) : IEnvironmentalEffectLinkService
{
    public async Task<bool> IsValidAsync(EnvironmentalEffectLink item)
    {
        if (item.TableValueId == null && item.EnvironmentalAssessmentDetailId == null && item.Type == null) return false;
        if (item.EnvironmentalAssessmentDetailId != null && !await environmentalAssessmentDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalAssessmentDetailId)) return false;
        return true;
    }
}
