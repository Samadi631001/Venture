using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureControlTypeQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControlTypeQueryFacade
{
    [RequirePermission(Permissions.VentureControlTypeRead)]
    public Task<Result<List<VentureControlTypeListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureControlTypeListDto>>>();

    [RequirePermission(Permissions.VentureControlTypeRead)]
    public Task<Result<VentureControlTypeDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureControlTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControlTypeRead)]
    public Task<Result<List<VentureControlTypeComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureControlTypeComboDto>>>();

}
