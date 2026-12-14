using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvActivity;
namespace RiskManagement.Presentation.Facade.Contracts.EnvActivity;
public interface IEnvActivityCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvActivityDto command);
    Task<Result<bool>> Edit(EditEnvActivityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
