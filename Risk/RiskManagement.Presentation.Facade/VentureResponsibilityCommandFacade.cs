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
    public async Task<Result<Guid>> Create(CreateVentureResponsibilityDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureResponsibilityDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureResponsibilityDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureResponsibilityDto, Result<bool>>(new DeleteVentureResponsibilityDto { Guid = guid, Revision = revision });
}
