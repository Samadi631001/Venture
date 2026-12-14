namespace RiskManagement.Domain.ImpactAgg.Service;
public interface IImpactService
{
    Task<bool> IsValidAsync(Impact item);
}
