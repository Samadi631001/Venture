using Epc.Company.Query;
using RiskManagement.Application.Contracts.ParameterFeatureEffects;
namespace RiskManagement.Presentation.Facade.Contracts.ParameterFeatureEffects;
public interface IParameterFeatureEffectsCommandFacade
{
    Task<Result<Guid>> Create(CreateParameterFeatureEffectsDto command);
    Task<Result<bool>> Edit(EditParameterFeatureEffectsDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
