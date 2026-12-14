using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliState;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControliState;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureControliStateCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControliStateCommandFacade
{
    [RequirePermission(Permissions.VentureControliStateWrite)]
    public Task<Result<Guid>> Create(CreateVentureControliStateDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureControliStateDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControliStateWrite)]
    public Task<Result<bool>> Edit(EditVentureControliStateDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureControliStateDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControliStateDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureControliStateDto, Result<bool>>(new DeleteVentureControliStateDto(guid, revision));

}
