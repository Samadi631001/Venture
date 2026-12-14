using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardFactor;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class JobHazardFactorCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IJobHazardFactorCommandFacade
{
    [RequirePermission(Permissions.JobHazardFactorWrite)]
    public Task<Result<Guid>> Create(CreateJobHazardFactorDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateJobHazardFactorDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardFactorWrite)]
    public Task<Result<bool>> Edit(EditJobHazardFactorDto command) =>
        responsiveCommandBusAsync.Dispatch<EditJobHazardFactorDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardFactorDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteJobHazardFactorDto, Result<bool>>(new DeleteJobHazardFactorDto { Guid = guid, Revision = revision });

}
