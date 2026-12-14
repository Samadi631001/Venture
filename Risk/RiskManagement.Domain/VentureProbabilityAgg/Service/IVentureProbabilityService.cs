namespace RiskManagement.Domain.VentureProbabilityAgg.Service;
public interface IVentureProbabilityService
{
    Task<bool> IsValidAsync(VentureProbability item);
}
