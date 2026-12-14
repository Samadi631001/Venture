using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazard;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazard;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardCommandFacade
{
    [RequirePermission(Permissions.JobHazardWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardWrite)]
    public Task<Result<bool>> Edit(EditJobHazardDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardDto, Result<bool>>(new DeleteJobHazardDto { Guid = guid, Revision = revision });

}
