using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeature;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeature;
public interface IEnvFeatureCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvFeatureDto command);
    Task<Result<bool>> Edit(EditEnvFeatureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
