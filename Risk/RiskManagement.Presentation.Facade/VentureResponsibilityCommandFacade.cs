using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibility;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureResponsibilityCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureResponsibilityCommandFacade
{
    [RequirePermission(Permissions.VentureResponsibilityWrite)]
    public Task<Result<Guid>> Create(CreateVentureResponsibilityDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureResponsibilityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureResponsibilityDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureResponsibilityDto, Result<bool>>(new DeleteVentureResponsibilityDto { Guid = guid, Revision = revision });

}
