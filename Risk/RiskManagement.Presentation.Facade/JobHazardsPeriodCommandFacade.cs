using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsPeriod;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardsPeriodCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardsPeriodCommandFacade
{
    [RequirePermission(Permissions.JobHazardsPeriodWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardsPeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardsPeriodDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardsPeriodWrite)]
    public Task<Result<bool>> Edit(EditJobHazardsPeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardsPeriodDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardsPeriodDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardsPeriodDto, Result<bool>>(new DeleteJobHazardsPeriodDto(guid, revision));

}
