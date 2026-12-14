using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardAnalysis;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
public interface IJobHazardAnalysisCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardAnalysisDto command);
    Task<Result<bool>> Edit(EditJobHazardAnalysisDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
