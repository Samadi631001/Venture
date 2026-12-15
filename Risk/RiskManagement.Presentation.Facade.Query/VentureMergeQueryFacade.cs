using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureMerge;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class VentureMergeQueryFacade(IQueryBusAsync queryBusAsync) : IVentureMergeQueryFacade
{
    [RequirePermission(Permissions.VentureMergeRead)]
    public async Task<Result<List<VentureMergeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<VentureMergeListDto>>>();

    [RequirePermission(Permissions.VentureMergeRead)]
    public async Task<Result<VentureMergeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<VentureMergeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureMergeRead)]
    public async Task<Result<List<VentureMergeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<VentureMergeComboDto>>>();
}
