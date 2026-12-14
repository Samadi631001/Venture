using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskSeverity;
namespace RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
public interface IRiskSeverityCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskSeverityDto command);
    Task<Result<bool>> Edit(EditRiskSeverityDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
