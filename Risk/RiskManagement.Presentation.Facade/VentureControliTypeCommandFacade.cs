using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControliType;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureControliTypeCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureControliTypeCommandFacade
{
    [RequirePermission(Permissions.VentureControliTypeWrite)]
    public Task<Result<Guid>> Create(CreateVentureControliTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureControliTypeDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureControliTypeWrite)]
    public Task<Result<bool>> Edit(EditVentureControliTypeDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureControliTypeDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureControliTypeDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureControliTypeDto, Result<bool>>(new DeleteVentureControliTypeDto(guid, revision));

}
