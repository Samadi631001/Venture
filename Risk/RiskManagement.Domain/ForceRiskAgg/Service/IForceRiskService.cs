namespace RiskManagement.Domain.ForceRiskAgg.Service;
public interface IForceRiskService
{
    Task<bool> IsValidAsync(ForceRisk item);
}
