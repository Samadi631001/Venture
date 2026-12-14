namespace RiskManagement.Domain.RiskHeaderAgg.Service;
public interface IRiskHeaderService
{
    Task<bool> IsValidAsync(RiskHeader item, int exceptId = 0);
}
