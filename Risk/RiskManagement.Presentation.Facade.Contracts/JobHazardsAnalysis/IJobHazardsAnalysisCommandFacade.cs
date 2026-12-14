using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsAnalysis;
public interface IJobHazardsAnalysisCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardsAnalysisDto command);
    Task<Result<bool>> Edit(EditJobHazardsAnalysisDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
