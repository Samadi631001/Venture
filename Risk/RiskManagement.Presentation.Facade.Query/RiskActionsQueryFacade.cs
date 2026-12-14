using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskActions;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskActions;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskActionsQueryFacade(IQueryBusAsync queryBusAsync) : IRiskActionsQueryFacade
{
    [RequirePermission(Permissions.RiskActionsRead)]
    public Task<Result<List<RiskActionsListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskActionsListDto>>>();

    [RequirePermission(Permissions.RiskActionsRead)]
    public Task<Result<RiskActionsDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskActionsDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskActionsRead)]
    public Task<Result<List<RiskActionsComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskActionsComboDto>>>();

}
