using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureCommandFacade
{
    [RequirePermission(Permissions.VentureWrite)]
    public async Task<Result<Guid>> Create(CreateVentureDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureWrite)]
    public async Task<Result<bool>> Edit(EditVentureDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureDto, Result<bool>>(new DeleteVentureDto { Guid = guid, Revision = revision });
}
