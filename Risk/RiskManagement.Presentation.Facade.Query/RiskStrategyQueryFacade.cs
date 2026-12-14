using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskStrategyQueryFacade(IQueryBusAsync queryBusAsync) : IRiskStrategyQueryFacade
{
    [RequirePermission(Permissions.RiskStrategyRead)]
    public Task<Result<List<RiskStrategyListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskStrategyListDto>>>();

    [RequirePermission(Permissions.RiskStrategyRead)]
    public Task<Result<RiskStrategyDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskStrategyDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskStrategyRead)]
    public Task<Result<List<RiskStrategyComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskStrategyComboDto>>>();

}
