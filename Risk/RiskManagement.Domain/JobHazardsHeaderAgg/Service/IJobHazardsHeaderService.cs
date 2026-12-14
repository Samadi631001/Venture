namespace RiskManagement.Domain.JobHazardsHeaderAgg.Service;
public interface IJobHazardsHeaderService
{
    Task<bool> IsValidAsync(JobHazardsHeader item);
}
