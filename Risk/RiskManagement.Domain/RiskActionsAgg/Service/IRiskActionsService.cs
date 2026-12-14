namespace RiskManagement.Domain.RiskActionsAgg.Service;
public interface IRiskActionsService
{
    Task<bool> IsValidAsync(RiskActions item);
}
