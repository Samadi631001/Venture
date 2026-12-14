using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
namespace RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsHdr;
public interface IEnvFeatureAndEffectsHdrCommandFacade
{
    Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsHdrDto command);
    Task<Result<bool>> Edit(EditEnvFeatureAndEffectsHdrDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
