namespace RiskManagement.Domain.GradeRiskAgg.Service;
public interface IGradeRiskService
{
    Task<bool> IsValidAsync(GradeRisk item);
}
