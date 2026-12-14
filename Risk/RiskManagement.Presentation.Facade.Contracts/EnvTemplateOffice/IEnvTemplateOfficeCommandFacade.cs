using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateOffice;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateOffice;
public interface IEnvTemplateOfficeCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvTemplateOfficeDto command);
    Task<Result<bool>> Edit(EditEnvTemplateOfficeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
