using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureDefault;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureDefault;
public interface IEnvFeatureDefaultCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvFeatureDefaultDto command);
    Task<Result<bool>> Edit(EditEnvFeatureDefaultDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
