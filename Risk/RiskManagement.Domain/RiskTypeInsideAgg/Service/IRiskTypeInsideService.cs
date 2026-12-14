namespace RiskManagement.Domain.RiskTypeInsideAgg.Service;
public interface IRiskTypeInsideService
{
    Task<bool> IsValidAsync(RiskTypeInside item);
}
