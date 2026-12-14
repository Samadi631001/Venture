namespace RiskManagement.Domain.RiskAnalysisAgg.Service;
public interface IRiskAnalysisService
{
    Task<bool> IsValidAsync(RiskAnalysis item);
}
