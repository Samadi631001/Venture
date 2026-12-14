namespace RiskManagement.Domain.JobHazardsAnalysisAgg.Service;
public interface IJobHazardsAnalysisService
{
    Task<bool> IsValidAsync(JobHazardsAnalysis item);
}
