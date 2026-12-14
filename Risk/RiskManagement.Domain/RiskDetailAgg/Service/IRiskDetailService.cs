namespace RiskManagement.Domain.RiskDetailAgg.Service;
public interface IRiskDetailService
{
    Task<bool> IsValidAsync(RiskDetail item);
}
