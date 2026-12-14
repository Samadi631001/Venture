using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAgent;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAgent;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardsAgentCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardsAgentCommandFacade
{
    [RequirePermission(Permissions.JobHazardsAgentWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardsAgentDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardsAgentDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardsAgentWrite)]
    public Task<Result<bool>> Edit(EditJobHazardsAgentDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardsAgentDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardsAgentDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardsAgentDto, Result<bool>>(new DeleteJobHazardsAgentDto(guid, revision));

}
