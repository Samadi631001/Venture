namespace RiskManagement.Domain.RiskFormAgg.Service;
public interface IRiskFormService
{
    Task<bool> IsValidAsync(RiskForm item);
}
