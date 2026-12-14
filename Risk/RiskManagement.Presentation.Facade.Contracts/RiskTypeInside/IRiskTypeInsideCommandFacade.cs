using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskTypeInside;
namespace RiskManagement.Presentation.Facade.Contracts.RiskTypeInside;
public interface IRiskTypeInsideCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskTypeInsideDto command);
    Task<Result<bool>> Edit(EditRiskTypeInsideDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
