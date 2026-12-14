namespace RiskManagement.Domain.StrategyAgg.Service;
public interface IStrategyService
{
    Task<bool> IsValidAsync(Strategy item);
}
