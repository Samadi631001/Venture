using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VenturePeriodAgg;
using RiskManagement.Domain.VenturePeriodAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VenturePeriodService() : IVenturePeriodService
{
    public Task<bool> IsValidAsync(VenturePeriod item)
    {
        if (item.StartDate?.Length > 10) return Task.FromResult(false);
        if (item.EndDate?.Length > 10) return Task.FromResult(false);
        if (item.PeriodDesc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && item.ClosePeriod == null && string.IsNullOrWhiteSpace(item.PeriodDesc) && item.IsDisplay == null && item.Fkey == null) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
