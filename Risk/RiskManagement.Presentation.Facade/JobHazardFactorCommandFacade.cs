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
    public async Task<Result<Guid>> Create(CreateJobHazardFactorDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateJobHazardFactorDto, Result<Guid>>(command);

    [RequirePermission(Permissions.JobHazardFactorWrite)]
    public async Task<Result<bool>> Edit(EditJobHazardFactorDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditJobHazardFactorDto, Result<bool>>(command);

    [RequirePermission(Permissions.JobHazardFactorDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteJobHazardFactorDto, Result<bool>>(new DeleteJobHazardFactorDto { Guid = guid, Revision = revision });
}
