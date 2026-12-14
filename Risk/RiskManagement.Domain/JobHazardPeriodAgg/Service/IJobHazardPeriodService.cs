namespace RiskManagement.Domain.JobHazardPeriodAgg.Service;
public interface IJobHazardPeriodService
{
    Task<bool> IsValidAsync(JobHazardPeriod item);
}
