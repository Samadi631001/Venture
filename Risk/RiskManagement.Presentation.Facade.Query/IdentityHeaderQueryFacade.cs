using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityHeader;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class IdentityHeaderQueryFacade(IQueryBusAsync queryBusAsync) : IIdentityHeaderQueryFacade
{
    [RequirePermission(Permissions.IdentityHeaderRead)]
    public Task<Result<List<IdentityHeaderListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<IdentityHeaderListDto>>>();

    [RequirePermission(Permissions.IdentityHeaderRead)]
    public Task<Result<IdentityHeaderDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<IdentityHeaderDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IdentityHeaderRead)]
    public Task<Result<List<IdentityHeaderComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<IdentityHeaderComboDto>>>();

}
