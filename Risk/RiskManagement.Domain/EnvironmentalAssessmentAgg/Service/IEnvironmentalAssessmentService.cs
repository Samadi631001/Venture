namespace RiskManagement.Domain.EnvironmentalAssessmentAgg.Service;
public interface IEnvironmentalAssessmentService
{
    Task<bool> IsValidAsync(EnvironmentalAssessment item);
}
