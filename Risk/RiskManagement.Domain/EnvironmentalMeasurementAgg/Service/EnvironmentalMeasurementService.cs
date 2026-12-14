using RiskManagement.Domain.EnvironmentalParameterAgg;
using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
namespace RiskManagement.Domain.EnvironmentalMeasurementAgg.Service;

public class EnvironmentalMeasurementService(IEnvironmentalParameterRepository environmentalParameterRepository, IEnvironmentalAssessmentDetailRepository environmentalAssessmentDetailRepository) : IEnvironmentalMeasurementService
{
    public async Task<bool> IsValidAsync(EnvironmentalMeasurement item)
    {
        if (item.EnvironmentalParameterGuid?.Length > 50) return false;
        if (item.EnvironmentalParameterId == null && item.ParameterQtyFeatureEffectsId == null && item.EnvironmentalAssessmentDetailId == null && item.Amount == null && string.IsNullOrWhiteSpace(item.EnvironmentalParameterGuid)) return false;
        if (item.EnvironmentalParameterId != null && !await environmentalParameterRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalParameterId)) return false;
        if (item.EnvironmentalAssessmentDetailId != null && !await environmentalAssessmentDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalAssessmentDetailId)) return false;
        return true;
    }
}
