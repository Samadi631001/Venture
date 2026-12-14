using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskActions;
namespace RiskManagement.Presentation.Facade.Contracts.RiskActions;
public interface IRiskActionsCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskActionsDto command);
    Task<Result<bool>> Edit(EditRiskActionsDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
