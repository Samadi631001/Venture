using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliState;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControliState;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureControliStateQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControliStateQueryFacade
{
    [RequirePermission(Permissions.VentureControliStateRead)]
    public Task<Result<List<VentureControliStateListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureControliStateListDto>>>();

    [RequirePermission(Permissions.VentureControliStateRead)]
    public Task<Result<VentureControliStateDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureControliStateDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControliStateRead)]
    public Task<Result<List<VentureControliStateComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureControliStateComboDto>>>();

}
