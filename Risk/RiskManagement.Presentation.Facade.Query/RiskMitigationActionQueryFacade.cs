using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class RiskMitigationActionQueryFacade(IQueryBusAsync queryBusAsync) : IRiskMitigationActionQueryFacade
{
    [RequirePermission(Permissions.RiskMitigationActionRead)]
    public Task<Result<List<RiskMitigationActionListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<RiskMitigationActionListDto>>>();

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    public Task<Result<RiskMitigationActionDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<RiskMitigationActionDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    public Task<Result<List<RiskMitigationActionComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<RiskMitigationActionComboDto>>>();

}
