namespace RiskManagement.Domain.JobHazardAnalysisAgg.Service;
public interface IJobHazardAnalysisService
{
    Task<bool> IsValidAsync(JobHazardAnalysis item);
}
