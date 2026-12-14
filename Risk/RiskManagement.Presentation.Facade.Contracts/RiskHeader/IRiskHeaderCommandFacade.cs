using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskHeader;
namespace RiskManagement.Presentation.Facade.Contracts.RiskHeader;
public interface IRiskHeaderCommandFacade
{
    Task<Result<Guid>> Create(CreateRiskHeaderDto command);
    Task<Result<bool>> Edit(EditRiskHeaderDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
