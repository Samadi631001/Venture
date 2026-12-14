namespace RiskManagement.Domain.VentureStrategyImpactAgg.Service;
public interface IVentureStrategyImpactService
{
    Task<bool> IsValidAsync(VentureStrategyImpact item);
}
