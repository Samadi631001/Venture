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
    public async Task<Result<List<RiskStrategyListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskStrategyListDto>>>();

    [RequirePermission(Permissions.RiskStrategyRead)]
    public async Task<Result<RiskStrategyDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskStrategyDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskStrategyRead)]
    public async Task<Result<List<RiskStrategyComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskStrategyComboDto>>>();
}
