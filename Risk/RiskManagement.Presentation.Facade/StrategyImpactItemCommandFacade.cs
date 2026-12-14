using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.StrategyImpactItem;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class StrategyImpactItemCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IStrategyImpactItemCommandFacade
{
    [RequirePermission(Permissions.StrategyImpactItemWrite)]
    public Task<Result<Guid>> Create(CreateStrategyImpactItemDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateStrategyImpactItemDto, Result<Guid>>(command);

    [RequirePermission(Permissions.StrategyImpactItemWrite)]
    public Task<Result<bool>> Edit(EditStrategyImpactItemDto command) =>
        responsiveCommandBusAsync.Dispatch<EditStrategyImpactItemDto, Result<bool>>(command);

    [RequirePermission(Permissions.StrategyImpactItemDelete)]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<DeleteStrategyImpactItemDto, Result<bool>>(new DeleteStrategyImpactItemDto { Guid = guid, Revision = revision });

}
