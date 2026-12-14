namespace RiskManagement.Domain.VenturePeriodAgg.Service;
public interface IVenturePeriodService
{
    Task<bool> IsValidAsync(VenturePeriod item);
}
