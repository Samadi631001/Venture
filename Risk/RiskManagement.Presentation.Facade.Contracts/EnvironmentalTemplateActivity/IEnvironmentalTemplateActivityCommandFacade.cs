using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
public interface IEnvironmentalTemplateActivityCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvironmentalTemplateActivityDto command);
    Task<Result<bool>> Edit(EditEnvironmentalTemplateActivityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
