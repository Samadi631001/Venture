using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMain;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskMain;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskMainQueryFacade(IQueryBusAsync queryBusAsync) : IRiskMainQueryFacade
{
    [RequirePermission(Permissions.RiskMainRead)]
    public Task<Result<List<RiskMainListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskMainListDto>>>();

    [RequirePermission(Permissions.RiskMainRead)]
    public Task<Result<RiskMainDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskMainDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskMainRead)]
    public Task<Result<List<RiskMainComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskMainComboDto>>>();

}
