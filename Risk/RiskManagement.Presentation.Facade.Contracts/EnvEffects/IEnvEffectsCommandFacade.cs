using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffects;
namespace RiskManagement.Presentation.Facade.Contracts.EnvEffects;
public interface IEnvEffectsCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvEffectsDto command);
    Task<Result<bool>> Edit(EditEnvEffectsDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
