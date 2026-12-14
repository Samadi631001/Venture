namespace RiskManagement.Domain.VenturePeriodAgg.Service;

public class VenturePeriodService : IVenturePeriodService
{
    public Task<bool> IsValidAsync(VenturePeriod item)
    {
        if (item.StartDate?.Length > 10) return Task.FromResult(false);
        if (item.EndDate?.Length > 10) return Task.FromResult(false);
        if (item.PeriodDescription?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && item.ClosePeriod == null && string.IsNullOrWhiteSpace(item.PeriodDescription) && item.IsVisible == null && item.RelatedId == null) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
