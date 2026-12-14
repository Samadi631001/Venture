using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskForm;
namespace RiskManagement.Presentation.Facade.Contracts.RiskForm;
public interface IRiskFormCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskFormDto command);
    Task<Result<bool>> Edit(EditRiskFormDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
