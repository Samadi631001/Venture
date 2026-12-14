using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.JobHazardsPeriodAgg;
using RiskManagement.Domain.JobHazardsPeriodAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class JobHazardsPeriodService() : IJobHazardsPeriodService
{
    public Task<bool> IsValidAsync(JobHazardsPeriod item)
    {
        if (item.StartDate?.Length > 10) return Task.FromResult(false);
        if (item.EndDate?.Length > 10) return Task.FromResult(false);
        if (item.PeriodDesc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && item.ClosePeriod == null && string.IsNullOrWhiteSpace(item.PeriodDesc) && item.IsDisplay == null && item.JobHazardsPeriodId == null) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
