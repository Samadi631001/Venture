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
    public async Task<Result<Guid>> Create(CreateVentureStrategyImpactDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateVentureStrategyImpactDto, Result<Guid>>(command);

    [RequirePermission(Permissions.VentureStrategyImpactWrite)]
    public async Task<Result<bool>> Edit(EditVentureStrategyImpactDto command) =>
        await responsiveCommandBusAsync.Dispatch<EditVentureStrategyImpactDto, Result<bool>>(command);

    [RequirePermission(Permissions.VentureStrategyImpactDelete)]
    public async Task<Result<bool>> Delete(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<DeleteVentureStrategyImpactDto, Result<bool>>(new DeleteVentureStrategyImpactDto { Guid = guid, Revision = revision });
}
