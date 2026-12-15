using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskTypeQueryFacade(IQueryBusAsync queryBusAsync) : IRiskTypeQueryFacade
{
    [RequirePermission(Permissions.RiskTypeRead)]
    public async Task<Result<List<RiskTypeListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskTypeListDto>>>();

    [RequirePermission(Permissions.RiskTypeRead)]
    public async Task<Result<RiskTypeDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskTypeDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskTypeRead)]
    public async Task<Result<List<RiskTypeComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskTypeComboDto>>>();
}
