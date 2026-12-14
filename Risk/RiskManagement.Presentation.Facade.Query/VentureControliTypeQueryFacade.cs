using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControliType;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureControliTypeQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControliTypeQueryFacade
{
    [RequirePermission(Permissions.VentureControliTypeRead)]
    public Task<Result<List<VentureControliTypeListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureControliTypeListDto>>>();

    [RequirePermission(Permissions.VentureControliTypeRead)]
    public Task<Result<VentureControliTypeDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureControliTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControliTypeRead)]
    public Task<Result<List<VentureControliTypeComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureControliTypeComboDto>>>();

}
