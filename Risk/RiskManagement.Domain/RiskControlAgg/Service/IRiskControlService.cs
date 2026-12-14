namespace RiskManagement.Domain.RiskControlAgg.Service;
public interface IRiskControlService
{
    Task<bool> IsValidAsync(RiskControl item);
}
