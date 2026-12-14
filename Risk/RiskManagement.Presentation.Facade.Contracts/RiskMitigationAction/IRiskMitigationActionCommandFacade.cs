using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMitigationAction;
namespace RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
public interface IRiskMitigationActionCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskMitigationActionDto command);
    Task<Result<bool>> Edit(EditRiskMitigationActionDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
