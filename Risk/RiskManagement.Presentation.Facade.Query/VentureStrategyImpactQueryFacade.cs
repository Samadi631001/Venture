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
    public async Task<Result<List<VentureStrategyImpactListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureStrategyImpactListDto>>>();

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    public async Task<Result<VentureStrategyImpactDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureStrategyImpactDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    public async Task<Result<List<VentureStrategyImpactComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureStrategyImpactComboDto>>>();
}
