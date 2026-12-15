using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControl;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureControlCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControlCommandFacade
{
    [RequirePermission(Permissions.VentureControlWrite)]
    public async Task<Result<Guid>> Create(CreateVentureControlDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureControlDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControlWrite)]
    public async Task<Result<bool>> Edit(EditVentureControlDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureControlDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControlDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureControlDto, Result<bool>>(new DeleteVentureControlDto { Guid = guid, Revision = revision });
}
