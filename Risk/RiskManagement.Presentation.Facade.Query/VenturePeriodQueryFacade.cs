using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VenturePeriodQueryFacade(IQueryBusAsync queryBusAsync) : IVenturePeriodQueryFacade
{
    [RequirePermission(Permissions.VenturePeriodRead)]
    public async Task<Result<List<VenturePeriodListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VenturePeriodListDto>>>();

    [RequirePermission(Permissions.VenturePeriodRead)]
    public async Task<Result<VenturePeriodDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VenturePeriodDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VenturePeriodRead)]
    public async Task<Result<List<VenturePeriodComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VenturePeriodComboDto>>>();
}
