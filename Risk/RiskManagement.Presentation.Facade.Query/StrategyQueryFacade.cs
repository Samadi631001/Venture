using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Strategy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Strategy;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class StrategyQueryFacade(IQueryBusAsync queryBusAsync) : IStrategyQueryFacade
{
    [RequirePermission(Permissions.StrategyRead)]
    public Task<Result<List<StrategyListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<StrategyListDto>>>();

    [RequirePermission(Permissions.StrategyRead)]
    public Task<Result<StrategyDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<StrategyDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.StrategyRead)]
    public Task<Result<List<StrategyComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<StrategyComboDto>>>();

}
