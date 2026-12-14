namespace RiskManagement.Domain.RiskAssessmentFormAgg.Service;
public interface IRiskAssessmentFormService
{
    Task<bool> IsValidAsync(RiskAssessmentForm item);
}
