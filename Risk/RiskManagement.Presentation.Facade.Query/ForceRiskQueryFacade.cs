using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.ForceRisk;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.ForceRisk;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class ForceRiskQueryFacade(IQueryBusAsync queryBusAsync) : IForceRiskQueryFacade
{
    [RequirePermission(Permissions.ForceRiskRead)]
    public Task<Result<List<ForceRiskListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<ForceRiskListDto>>>();

    [RequirePermission(Permissions.ForceRiskRead)]
    public Task<Result<ForceRiskDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<ForceRiskDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ForceRiskRead)]
    public Task<Result<List<ForceRiskComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<ForceRiskComboDto>>>();

}
