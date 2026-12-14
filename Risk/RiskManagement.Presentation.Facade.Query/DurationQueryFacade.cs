using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Duration;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Duration;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class DurationQueryFacade(IQueryBusAsync queryBusAsync) : IDurationQueryFacade
{
    [RequirePermission(Permissions.DurationRead)]
    public Task<Result<List<DurationListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<DurationListDto>>>();

    [RequirePermission(Permissions.DurationRead)]
    public Task<Result<DurationDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<DurationDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DurationRead)]
    public Task<Result<List<DurationComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<DurationComboDto>>>();

}
