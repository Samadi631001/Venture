using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VentureControli;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VentureControli;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VentureControliQueryFacade(IQueryBusAsync queryBusAsync) : IVentureControliQueryFacade
{
    [RequirePermission(Permissions.VentureControliRead)]
    public Task<Result<List<VentureControliListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VentureControliListDto>>>();

    [RequirePermission(Permissions.VentureControliRead)]
    public Task<Result<VentureControliDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VentureControliDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VentureControliRead)]
    public Task<Result<List<VentureControliComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VentureControliComboDto>>>();

}
