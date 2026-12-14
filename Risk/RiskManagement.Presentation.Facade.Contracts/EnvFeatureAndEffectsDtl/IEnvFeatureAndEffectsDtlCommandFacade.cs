using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsDtl;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsDtl;
public interface IEnvFeatureAndEffectsDtlCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsDtlDto command);
    Task<Result<bool>> Edit(EditEnvFeatureAndEffectsDtlDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
