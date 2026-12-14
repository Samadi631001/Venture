using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffectsList;
namespace RiskManagement.Presentation.Facade.Contracts.EnvEffectsList;
public interface IEnvEffectsListCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvEffectsListDto command);
    Task<Result<bool>> Edit(EditEnvEffectsListDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
