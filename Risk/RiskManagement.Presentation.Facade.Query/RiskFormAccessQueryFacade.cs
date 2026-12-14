using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormAccess;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskFormAccess;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskFormAccessQueryFacade(IQueryBusAsync queryBusAsync) : IRiskFormAccessQueryFacade
{
    [RequirePermission(Permissions.RiskFormAccessRead)]
    public Task<Result<List<RiskFormAccessListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskFormAccessListDto>>>();

    [RequirePermission(Permissions.RiskFormAccessRead)]
    public Task<Result<RiskFormAccessDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskFormAccessDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskFormAccessRead)]
    public Task<Result<List<RiskFormAccessComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskFormAccessComboDto>>>();

}
