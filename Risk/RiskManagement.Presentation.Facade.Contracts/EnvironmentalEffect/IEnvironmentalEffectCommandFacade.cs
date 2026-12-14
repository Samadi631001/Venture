using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
public interface IEnvironmentalEffectCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalEffectDto command);
    Task<Result<bool>> Edit(EditEnvironmentalEffectDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
