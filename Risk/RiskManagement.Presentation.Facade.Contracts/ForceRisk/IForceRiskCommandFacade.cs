using Epc.Company.Query;
using RiskManagement.Application.Contracts.ForceRisk;
namespace RiskManagement.Presentation.Facade.Contracts.ForceRisk;
public interface IForceRiskCommandFacade
{
    Task<Result<Guid>> Create(CreateForceRiskDto command);
    Task<Result<bool>> Edit(EditForceRiskDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
