using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureStrategyImpactQueryFacade(IQueryBusAsync queryBusAsync) : IVentureStrategyImpactQueryFacade
{
    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    public Task<Result<List<VentureStrategyImpactListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureStrategyImpactListDto>>>();

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    public Task<Result<VentureStrategyImpactDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureStrategyImpactDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    public Task<Result<List<VentureStrategyImpactComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureStrategyImpactComboDto>>>();

}
