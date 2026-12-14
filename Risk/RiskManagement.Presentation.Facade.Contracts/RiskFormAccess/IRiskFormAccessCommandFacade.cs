using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormAccess;
namespace RiskManagement.Presentation.Facade.Contracts.RiskFormAccess;
public interface IRiskFormAccessCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskFormAccessDto command);
    Task<Result<bool>> Edit(EditRiskFormAccessDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
