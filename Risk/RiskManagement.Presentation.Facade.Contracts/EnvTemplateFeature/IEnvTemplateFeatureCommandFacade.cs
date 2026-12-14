using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateFeature;
namespace RiskManagement.Presentation.Facade.Contracts.EnvTemplateFeature;
public interface IEnvTemplateFeatureCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvTemplateFeatureDto command);
    Task<Result<bool>> Edit(EditEnvTemplateFeatureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
