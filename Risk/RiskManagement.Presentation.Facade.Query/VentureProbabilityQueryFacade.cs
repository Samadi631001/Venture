using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureProbability;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureProbabilityQueryFacade(IQueryBusAsync queryBusAsync) : IVentureProbabilityQueryFacade
{
    [RequirePermission(Permissions.VentureProbabilityRead)]
    public async Task<Result<List<VentureProbabilityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureProbabilityListDto>>>();

    [RequirePermission(Permissions.VentureProbabilityRead)]
    public async Task<Result<VentureProbabilityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureProbabilityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureProbabilityRead)]
    public async Task<Result<List<VentureProbabilityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureProbabilityComboDto>>>();
}
