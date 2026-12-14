namespace RiskManagement.Domain.RiskMitigationActionAgg.Service;
public interface IRiskMitigationActionService
{
    Task<bool> IsValidAsync(RiskMitigationAction item);
}
