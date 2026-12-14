namespace RiskManagement.Domain.RiskMainAgg.Service;
public interface IRiskMainService
{
    Task<bool> IsValidAsync(RiskMain item);
}
