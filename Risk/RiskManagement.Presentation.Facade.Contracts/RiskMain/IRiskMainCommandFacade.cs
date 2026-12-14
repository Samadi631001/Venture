using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMain;
namespace RiskManagement.Presentation.Facade.Contracts.RiskMain;
public interface IRiskMainCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskMainDto command);
    Task<Result<bool>> Edit(EditRiskMainDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
