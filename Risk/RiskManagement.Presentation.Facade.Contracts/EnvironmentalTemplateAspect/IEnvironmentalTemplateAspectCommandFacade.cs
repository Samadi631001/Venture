using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
public interface IEnvironmentalTemplateAspectCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalTemplateAspectDto command);
    Task<Result<bool>> Edit(EditEnvironmentalTemplateAspectDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
