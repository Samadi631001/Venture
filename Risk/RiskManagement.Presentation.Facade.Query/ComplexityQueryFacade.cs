using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.Complexity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Complexity;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class ComplexityQueryFacade(IQueryBusAsync queryBusAsync) : IComplexityQueryFacade
{
    [RequirePermission(Permissions.ComplexityRead)]
    public async Task<Result<List<ComplexityListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<ComplexityListDto>>>();

    [RequirePermission(Permissions.ComplexityRead)]
    public async Task<Result<ComplexityDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<ComplexityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.ComplexityRead)]
    public async Task<Result<List<ComplexityComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<ComplexityComboDto>>>();
}
