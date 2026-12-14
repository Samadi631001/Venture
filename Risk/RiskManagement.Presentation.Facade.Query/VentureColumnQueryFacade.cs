using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureColumnQueryFacade(IQueryBusAsync queryBusAsync) : IVentureColumnQueryFacade
{
    [RequirePermission(Permissions.VentureColumnRead)]
    public Task<Result<List<VentureColumnListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureColumnListDto>>>();

    [RequirePermission(Permissions.VentureColumnRead)]
    public Task<Result<VentureColumnDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureColumnDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureColumnRead)]
    public Task<Result<List<VentureColumnComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureColumnComboDto>>>();

}
