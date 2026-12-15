using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class StrategyImpactItemQueryFacade(IQueryBusAsync queryBusAsync) : IStrategyImpactItemQueryFacade
{
    [RequirePermission(Permissions.StrategyImpactItemRead)]
    public async Task<Result<List<StrategyImpactItemListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<StrategyImpactItemListDto>>>();

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    public async Task<Result<StrategyImpactItemDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<StrategyImpactItemDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    public async Task<Result<List<StrategyImpactItemComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<StrategyImpactItemComboDto>>>();
}
