using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityComManage;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class IdentityComManageQueryFacade(IQueryBusAsync queryBusAsync) : IIdentityComManageQueryFacade
{
    [RequirePermission(Permissions.IdentityComManageRead)]
    public Task<Result<List<IdentityComManageListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<IdentityComManageListDto>>>();

    [RequirePermission(Permissions.IdentityComManageRead)]
    public Task<Result<IdentityComManageDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<IdentityComManageDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IdentityComManageRead)]
    public Task<Result<List<IdentityComManageComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<IdentityComManageComboDto>>>();

}
