using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffectLink;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
public interface IEnvironmentalEffectLinkCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalEffectLinkDto command);
    Task<Result<bool>> Edit(EditEnvironmentalEffectLinkDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
