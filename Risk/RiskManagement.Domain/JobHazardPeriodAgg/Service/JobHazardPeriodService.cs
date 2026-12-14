namespace RiskManagement.Domain.JobHazardPeriodAgg.Service;

public class JobHazardPeriodService : IJobHazardPeriodService
{
    public Task<bool> IsValidAsync(JobHazardPeriod item)
    {
        if (item.StartDate?.Length > 10) return Task.FromResult(false);
        if (item.EndDate?.Length > 10) return Task.FromResult(false);
        if (item.PeriodDescription?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && item.ClosePeriod == null && string.IsNullOrWhiteSpace(item.PeriodDescription) && item.IsVisible == null && item.JobHazardPeriodId == null) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
