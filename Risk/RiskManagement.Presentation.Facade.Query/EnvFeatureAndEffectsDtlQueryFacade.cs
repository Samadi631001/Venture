using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsDtl;
using Epc.Application.Query;
namespace RiskManagement.Presentation.Facade.Query;
public class EnvFeatureAndEffectsDtlQueryFacade(IQueryBusAsync queryBusAsync) : IEnvFeatureAndEffectsDtlQueryFacade
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    public Task<Result<List<EnvFeatureAndEffectsDtlListDto>>> List() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureAndEffectsDtlListDto>>>();

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    public Task<Result<EnvFeatureAndEffectsDtlDetailDto>> GetDetails(Guid guid) =>
        queryBusAsync.Dispatch<Result<EnvFeatureAndEffectsDtlDetailDto>, Guid>(guid);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    public Task<Result<List<EnvFeatureAndEffectsDtlComboDto>>> GetForCombo() =>
        queryBusAsync.Dispatch<Result<List<EnvFeatureAndEffectsDtlComboDto>>>();

}
