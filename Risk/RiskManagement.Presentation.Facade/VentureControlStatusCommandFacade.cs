using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureControlStatusCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControlStatusCommandFacade
{
    [RequirePermission(Permissions.VentureControlStatusWrite)]
    public async Task<Result<Guid>> Create(CreateVentureControlStatusDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureControlStatusDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControlStatusWrite)]
    public async Task<Result<bool>> Edit(EditVentureControlStatusDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureControlStatusDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControlStatusDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureControlStatusDto, Result<bool>>(new DeleteVentureControlStatusDto { Guid = guid, Revision = revision });
}
