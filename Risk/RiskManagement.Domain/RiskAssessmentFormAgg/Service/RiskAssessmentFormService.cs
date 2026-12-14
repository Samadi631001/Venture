namespace RiskManagement.Domain.RiskAssessmentFormAgg.Service;

public class RiskAssessmentFormService : IRiskAssessmentFormService
{
    public Task<bool> IsValidAsync(RiskAssessmentForm item)
    {
        if (item.Name?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Name)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
