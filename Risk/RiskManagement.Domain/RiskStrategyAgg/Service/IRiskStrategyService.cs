namespace RiskManagement.Domain.RiskStrategyAgg.Service;
public interface IRiskStrategyService
{
    Task<bool> IsValidAsync(RiskStrategy item);
}
