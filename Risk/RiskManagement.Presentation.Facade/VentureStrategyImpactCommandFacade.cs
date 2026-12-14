using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureStrategyImpact;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class VentureStrategyImpactCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IVentureStrategyImpactCommandFacade
{
    [RequirePermission(Permissions.VentureStrategyImpactWrite)]
    public Task<Result<Guid>> Create(CreateVentureStrategyImpactDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateVentureStrategyImpactDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureStrategyImpactWrite)]
    public Task<Result<bool>> Edit(EditVentureStrategyImpactDto command) =>
        responsiveCommandBusAsync.Dispatch<EditVentureStrategyImpactDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureStrategyImpactDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteVentureStrategyImpactDto, Result<bool>>(new DeleteVentureStrategyImpactDto { Guid = guid, Revision = revision });

}
