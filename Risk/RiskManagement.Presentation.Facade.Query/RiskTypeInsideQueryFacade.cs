using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskTypeInside;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskTypeInside;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskTypeInsideQueryFacade(IQueryBusAsync queryBusAsync) : IRiskTypeInsideQueryFacade
{
    [RequirePermission(Permissions.RiskTypeInsideRead)]
    public Task<Result<List<RiskTypeInsideListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskTypeInsideListDto>>>();

    [RequirePermission(Permissions.RiskTypeInsideRead)]
    public Task<Result<RiskTypeInsideDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskTypeInsideDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskTypeInsideRead)]
    public Task<Result<List<RiskTypeInsideComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskTypeInsideComboDto>>>();

}
