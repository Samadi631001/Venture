namespace RiskManagement.Domain.JobHazardFactorAgg.Service;
public interface IJobHazardFactorService
{
    Task<bool> IsValidAsync(JobHazardFactor item);
}
