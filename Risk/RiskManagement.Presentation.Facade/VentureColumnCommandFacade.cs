using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureColumnCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureColumnCommandFacade
{
    [RequirePermission(Permissions.VentureColumnWrite)]
    public async Task<Result<Guid>> Create(CreateVentureColumnDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureColumnDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureColumnWrite)]
    public async Task<Result<bool>> Edit(EditVentureColumnDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureColumnDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureColumnDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureColumnDto, Result<bool>>(new DeleteVentureColumnDto { Guid = guid, Revision = revision });
}
