namespace RiskManagement.Domain.EnvironmentalAssessmentDetailAgg.Service;
public interface IEnvironmentalAssessmentDetailService
{
    Task<bool> IsValidAsync(EnvironmentalAssessmentDetail item);
}
