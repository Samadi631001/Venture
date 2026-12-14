namespace RiskManagement.Domain.ImpactScopeAgg.Service;
public interface IImpactScopeService
{
    Task<bool> IsValidAsync(ImpactScope item);
}
