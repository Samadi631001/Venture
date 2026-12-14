namespace RiskManagement.Domain.JobHazardsAgentAgg.Service;
public interface IJobHazardsAgentService
{
    Task<bool> IsValidAsync(JobHazardsAgent item);
}
