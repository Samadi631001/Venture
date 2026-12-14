using Epc.Company.Query;
using RiskManagement.Application.Contracts.QFeatureEffects;
namespace RiskManagement.Presentation.Facade.Contracts.QFeatureEffects;
public interface IQFeatureEffectsCommandFacade
{
    Task<Result<Guid>> Create(CreateQFeatureEffectsDto command);
    Task<Result<bool>> Edit(EditQFeatureEffectsDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
