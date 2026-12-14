using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComControl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.IdentityComControl;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class IdentityComControlQueryFacade(IQueryBusAsync queryBusAsync) : IIdentityComControlQueryFacade
{
    [RequirePermission(Permissions.IdentityComControlRead)]
    public Task<Result<List<IdentityComControlListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<IdentityComControlListDto>>>();

    [RequirePermission(Permissions.IdentityComControlRead)]
    public Task<Result<IdentityComControlDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<IdentityComControlDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.IdentityComControlRead)]
    public Task<Result<List<IdentityComControlComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<IdentityComControlComboDto>>>();

}
