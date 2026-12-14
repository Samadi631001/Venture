using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositive;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.VenturePositive;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class VenturePositiveQueryFacade(IQueryBusAsync queryBusAsync) : IVenturePositiveQueryFacade
{
    [RequirePermission(Permissions.VenturePositiveRead)]
    public Task<Result<List<VenturePositiveListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<VenturePositiveListDto>>>();

    [RequirePermission(Permissions.VenturePositiveRead)]
    public Task<Result<VenturePositiveDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<VenturePositiveDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.VenturePositiveRead)]
    public Task<Result<List<VenturePositiveComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<VenturePositiveComboDto>>>();

}
