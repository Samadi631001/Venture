using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffectsList;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvEffectsList;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvEffectsListQueryFacade(IQueryBusAsync queryBusAsync) : IEnvEffectsListQueryFacade
{
    [RequirePermission(Permissions.EnvEffectsListRead)]
    public Task<Result<List<EnvEffectsListListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvEffectsListListDto>>>();

    [RequirePermission(Permissions.EnvEffectsListRead)]
    public Task<Result<EnvEffectsListDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvEffectsListDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvEffectsListRead)]
    public Task<Result<List<EnvEffectsListComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvEffectsListComboDto>>>();

}
