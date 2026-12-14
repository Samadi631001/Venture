using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvActivity;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvActivity;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvActivityQueryFacade(IQueryBusAsync queryBusAsync) : IEnvActivityQueryFacade
{
    [RequirePermission(Permissions.EnvActivityRead)]
    public Task<Result<List<EnvActivityListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvActivityListDto>>>();

    [RequirePermission(Permissions.EnvActivityRead)]
    public Task<Result<EnvActivityDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvActivityDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvActivityRead)]
    public Task<Result<List<EnvActivityComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvActivityComboDto>>>();

}
