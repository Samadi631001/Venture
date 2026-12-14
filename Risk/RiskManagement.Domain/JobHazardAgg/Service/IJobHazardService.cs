namespace RiskManagement.Domain.JobHazardAgg.Service;
public interface IJobHazardService
{
    Task<bool> IsValidAsync(JobHazard item);
}
