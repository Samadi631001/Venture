namespace RiskManagement.Domain.JobHazardsPeriodAgg.Service;
public interface IJobHazardsPeriodService
{
    Task<bool> IsValidAsync(JobHazardsPeriod item);
}
