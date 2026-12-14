using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureControlStatusQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControlStatusQueryFacade
{
    [RequirePermission(Permissions.VentureControlStatusRead)]
    public Task<Result<List<VentureControlStatusListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureControlStatusListDto>>>();

    [RequirePermission(Permissions.VentureControlStatusRead)]
    public Task<Result<VentureControlStatusDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureControlStatusDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControlStatusRead)]
    public Task<Result<List<VentureControlStatusComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureControlStatusComboDto>>>();

}
