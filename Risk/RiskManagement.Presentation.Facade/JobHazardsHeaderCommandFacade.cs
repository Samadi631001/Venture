using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsHeader;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardsHeaderCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardsHeaderCommandFacade
{
    [RequirePermission(Permissions.JobHazardsHeaderWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardsHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardsHeaderDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardsHeaderWrite)]
    public Task<Result<bool>> Edit(EditJobHazardsHeaderDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardsHeaderDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardsHeaderDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardsHeaderDto, Result<bool>>(new DeleteJobHazardsHeaderDto(guid, revision));

}
