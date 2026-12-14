using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControli;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControli;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureControliCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControliCommandFacade
{
    [RequirePermission(Permissions.VentureControliWrite)]
    public Task<Result<Guid>> Create(CreateVentureControliDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureControliDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControliWrite)]
    public Task<Result<bool>> Edit(EditVentureControliDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureControliDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControliDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureControliDto, Result<bool>>(new DeleteVentureControliDto(guid, revision));

}
