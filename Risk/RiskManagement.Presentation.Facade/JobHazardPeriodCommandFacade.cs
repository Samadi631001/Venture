using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardPeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardPeriodCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardPeriodCommandFacade
{
    [RequirePermission(Permissions.JobHazardPeriodWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardPeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardPeriodDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardPeriodWrite)]
    public Task<Result<bool>> Edit(EditJobHazardPeriodDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardPeriodDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardPeriodDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardPeriodDto, Result<bool>>(new DeleteJobHazardPeriodDto { Guid = guid, Revision = revision });

}
