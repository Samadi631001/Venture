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
    public Task<Result<List<HazardTypeListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<HazardTypeListDto>>>();

    [RequirePermission(Permissions.HazardTypeRead)]
    public Task<Result<HazardTypeDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<HazardTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.HazardTypeRead)]
    public Task<Result<List<HazardTypeComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<HazardTypeComboDto>>>();

}
