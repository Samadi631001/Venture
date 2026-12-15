using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ProbabilityQueryFacade(IQueryBusAsync queryBusAsync) : IProbabilityQueryFacade
{
    [RequirePermission(Permissions.ProbabilityRead)]
    public async Task<Result<List<ProbabilityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ProbabilityListDto>>>();

    [RequirePermission(Permissions.ProbabilityRead)]
    public async Task<Result<ProbabilityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ProbabilityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ProbabilityRead)]
    public async Task<Result<List<ProbabilityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ProbabilityComboDto>>>();
}
