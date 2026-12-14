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
    public Task<Result<List<ImpactScopeListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ImpactScopeListDto>>>();

    [RequirePermission(Permissions.ImpactScopeRead)]
    public Task<Result<ImpactScopeDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ImpactScopeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ImpactScopeRead)]
    public Task<Result<List<ImpactScopeComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ImpactScopeComboDto>>>();

}
