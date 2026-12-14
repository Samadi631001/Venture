using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
namespace RiskManagement.Presentation.Facade.Contracts.RiskControl;
public interface IRiskControlCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskControlDto command);
    Task<Result<bool>> Edit(EditRiskControlDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
