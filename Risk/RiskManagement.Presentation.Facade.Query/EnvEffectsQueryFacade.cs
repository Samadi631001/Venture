using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvEffects;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvEffectsQueryFacade(IQueryBusAsync queryBusAsync) : IEnvEffectsQueryFacade
{
    [RequirePermission(Permissions.EnvEffectsRead)]
    public Task<Result<List<EnvEffectsListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvEffectsListDto>>>();

    [RequirePermission(Permissions.EnvEffectsRead)]
    public Task<Result<EnvEffectsDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvEffectsDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvEffectsRead)]
    public Task<Result<List<EnvEffectsComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvEffectsComboDto>>>();

}
