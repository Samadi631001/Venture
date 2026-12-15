using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Compatibility;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class CompatibilityQueryFacade(IQueryBusAsync queryBusAsync) : ICompatibilityQueryFacade
{
    [RequirePermission(Permissions.CompatibilityRead)]
    public async Task<Result<List<CompatibilityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<CompatibilityListDto>>>();

    [RequirePermission(Permissions.CompatibilityRead)]
    public async Task<Result<CompatibilityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<CompatibilityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.CompatibilityRead)]
    public async Task<Result<List<CompatibilityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<CompatibilityComboDto>>>();
}
