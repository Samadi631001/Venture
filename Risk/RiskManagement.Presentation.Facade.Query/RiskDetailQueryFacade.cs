using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskDetail;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskDetailQueryFacade(IQueryBusAsync queryBusAsync) : IRiskDetailQueryFacade
{
    [RequirePermission(Permissions.RiskDetailRead)]
    public async Task<Result<List<RiskDetailListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskDetailListDto>>>();

    [RequirePermission(Permissions.RiskDetailRead)]
    public async Task<Result<RiskDetailDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskDetailDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskDetailRead)]
    public async Task<Result<List<RiskDetailComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskDetailComboDto>>>();
}
