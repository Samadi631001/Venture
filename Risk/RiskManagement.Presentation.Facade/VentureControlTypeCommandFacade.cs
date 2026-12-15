using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureControlTypeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControlTypeCommandFacade
{
    [RequirePermission(Permissions.VentureControlTypeWrite)]
    public async Task<Result<Guid>> Create(CreateVentureControlTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureControlTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControlTypeWrite)]
    public async Task<Result<bool>> Edit(EditVentureControlTypeDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureControlTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControlTypeDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureControlTypeDto, Result<bool>>(new DeleteVentureControlTypeDto { Guid = guid, Revision = revision });
}
