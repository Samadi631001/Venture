using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Duration;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Duration;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class DurationCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IDurationCommandFacade
{
    [RequirePermission(Permissions.DurationWrite)]
    public async Task<Result<Guid>> Create(CreateDurationDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateDurationDto, Result<Guid>>(command);

    [RequirePermission(Permissions.DurationWrite)]
    public async Task<Result<bool>> Edit(EditDurationDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditDurationDto, Result<bool>>(command);

    [RequirePermission(Permissions.DurationDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteDurationDto, Result<bool>>(new DeleteDurationDto { Guid = guid, Revision = revision });
}
