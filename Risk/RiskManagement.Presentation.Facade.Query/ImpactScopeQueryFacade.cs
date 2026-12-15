using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ImpactScope;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ImpactScope;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ImpactScopeQueryFacade(IQueryBusAsync queryBusAsync) : IImpactScopeQueryFacade
{
    [RequirePermission(Permissions.ImpactScopeRead)]
    public async Task<Result<List<ImpactScopeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ImpactScopeListDto>>>();

    [RequirePermission(Permissions.ImpactScopeRead)]
    public async Task<Result<ImpactScopeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ImpactScopeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImpactScopeRead)]
    public async Task<Result<List<ImpactScopeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ImpactScopeComboDto>>>();
}
