using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibleUnit;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
using Epc.Application.Command;

namespace RiskManagement.Presentation.Facade.Command;

public class VentureResponsibleUnitCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureResponsibleUnitCommandFacade
{
    [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
    public async Task<Result<Guid>> Create(CreateVentureResponsibleUnitDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureResponsibleUnitDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
    public async Task<Result<bool>> Edit(EditVentureResponsibleUnitDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureResponsibleUnitDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureResponsibleUnitDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureResponsibleUnitDto, Result<bool>>(new DeleteVentureResponsibleUnitDto { Guid = guid, Revision = revision });
}
