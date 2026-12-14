namespace RiskManagement.Domain.CompatibilityAgg.Service;
public interface ICompatibilityService
{
    Task<bool> IsValidAsync(Compatibility item);
}
