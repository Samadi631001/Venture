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
    public Task<Result<List<CompatibilityListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<CompatibilityListDto>>>();

    [RequirePermission(Permissions.CompatibilityRead)]
    public Task<Result<CompatibilityDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<CompatibilityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.CompatibilityRead)]
    public Task<Result<List<CompatibilityComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<CompatibilityComboDto>>>();

}
