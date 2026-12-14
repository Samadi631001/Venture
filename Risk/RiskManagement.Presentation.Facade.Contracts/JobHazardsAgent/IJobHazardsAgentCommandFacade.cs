using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAgent;
namespace RiskManagement.Presentation.Facade.Contracts.JobHazardsAgent;
public interface IJobHazardsAgentCommandFacade
{
    Task<Result<Guid>> Create(CreateJobHazardsAgentDto command);
    Task<Result<bool>> Edit(EditJobHazardsAgentDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
