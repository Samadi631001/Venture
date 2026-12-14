using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsDtl;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsDtl;
public interface IEnvFeatureAndEffectsDtlQueryFacade
{
    Task<Result<List<EnvFeatureAndEffectsDtlListDto>>> List();
    Task<Result<EnvFeatureAndEffectsDtlDetailDto>> GetDetails(Guid guid);
    Task<Result<List<EnvFeatureAndEffectsDtlComboDto>>> GetForCombo();
}
