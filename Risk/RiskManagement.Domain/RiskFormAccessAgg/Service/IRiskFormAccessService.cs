namespace RiskManagement.Domain.RiskFormAccessAgg.Service;
public interface IRiskFormAccessService
{
    Task<bool> IsValidAsync(RiskFormAccess item);
}
