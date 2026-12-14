using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumnName;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureColumnName;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureColumnNameQueryFacade(IQueryBusAsync queryBusAsync) : IVentureColumnNameQueryFacade
{
    [RequirePermission(Permissions.VentureColumnNameRead)]
    public Task<Result<List<VentureColumnNameListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureColumnNameListDto>>>();

    [RequirePermission(Permissions.VentureColumnNameRead)]
    public Task<Result<VentureColumnNameDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureColumnNameDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureColumnNameRead)]
    public Task<Result<List<VentureColumnNameComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureColumnNameComboDto>>>();

}
