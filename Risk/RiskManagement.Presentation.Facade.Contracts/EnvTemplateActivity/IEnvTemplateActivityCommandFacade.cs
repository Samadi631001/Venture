using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateActivity;
public interface IEnvTemplateActivityCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvTemplateActivityDto command);
    Task<Result<bool>> Edit(EditEnvTemplateActivityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
