using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskSeverityQueryFacade(IQueryBusAsync queryBusAsync) : IRiskSeverityQueryFacade
{
    [RequirePermission(Permissions.RiskSeverityRead)]
    public async Task<Result<List<RiskSeverityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskSeverityListDto>>>();

    [RequirePermission(Permissions.RiskSeverityRead)]
    public async Task<Result<RiskSeverityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskSeverityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskSeverityRead)]
    public async Task<Result<List<RiskSeverityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskSeverityComboDto>>>();
}
