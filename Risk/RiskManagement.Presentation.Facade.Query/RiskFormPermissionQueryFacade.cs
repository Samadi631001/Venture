using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
using Epc.Application.Query;

namespace RiskManagement.Presentation.Facade.Query;

public class RiskFormPermissionQueryFacade(IQueryBusAsync queryBusAsync) : IRiskFormPermissionQueryFacade
{
    [RequirePermission(Permissions.RiskFormPermissionRead)]
    public async Task<Result<List<RiskFormPermissionListDto>>> List() =>
        await queryBusAsync.Dispatch<Result<List<RiskFormPermissionListDto>>>();

    [RequirePermission(Permissions.RiskFormPermissionRead)]
    public async Task<Result<RiskFormPermissionDetailDto>> GetDetails(Guid guid) =>
        await queryBusAsync.Dispatch<Result<RiskFormPermissionDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.RiskFormPermissionRead)]
    public async Task<Result<List<RiskFormPermissionComboDto>>> GetForCombo() =>
        await queryBusAsync.Dispatch<Result<List<RiskFormPermissionComboDto>>>();
}
