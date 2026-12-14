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
    public Task<Result<List<StrategyImpactItemListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<StrategyImpactItemListDto>>>();

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    public Task<Result<StrategyImpactItemDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<StrategyImpactItemDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    public Task<Result<List<StrategyImpactItemComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<StrategyImpactItemComboDto>>>();

}
