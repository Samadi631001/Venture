using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskDetail;
namespace RiskManagement.Presentation.Facade.Contracts.RiskDetail;
public interface IRiskDetailCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskDetailDto command);
    Task<Result<bool>> Edit(EditRiskDetailDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
