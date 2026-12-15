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
    public async Task<Result<List<DurationListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<DurationListDto>>>();

    [RequirePermission(Permissions.DurationRead)]
    public async Task<Result<DurationDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<DurationDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.DurationRead)]
    public async Task<Result<List<DurationComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<DurationComboDto>>>();
}
