using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureResponse;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureResponseQueryFacade(IQueryBusAsync queryBusAsync) : IVentureResponseQueryFacade
{
    [RequirePermission(Permissions.VentureResponseRead)]
    public Task<Result<List<VentureResponseListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureResponseListDto>>>();

    [RequirePermission(Permissions.VentureResponseRead)]
    public Task<Result<VentureResponseDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureResponseDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureResponseRead)]
    public Task<Result<List<VentureResponseComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureResponseComboDto>>>();

}
