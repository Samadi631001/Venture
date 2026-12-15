using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.HazardType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.HazardType;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class HazardTypeQueryFacade(IQueryBusAsync queryBusAsync) : IHazardTypeQueryFacade
{
    [RequirePermission(Permissions.HazardTypeRead)]
    public async Task<Result<List<HazardTypeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<HazardTypeListDto>>>();

    [RequirePermission(Permissions.HazardTypeRead)]
    public async Task<Result<HazardTypeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<HazardTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.HazardTypeRead)]
    public async Task<Result<List<HazardTypeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<HazardTypeComboDto>>>();
}
