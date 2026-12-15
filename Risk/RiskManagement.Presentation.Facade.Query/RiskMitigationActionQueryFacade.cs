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
    public async Task<Result<List<RiskMitigationActionListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskMitigationActionListDto>>>();

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    public async Task<Result<RiskMitigationActionDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskMitigationActionDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    public async Task<Result<List<RiskMitigationActionComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskMitigationActionComboDto>>>();
}
