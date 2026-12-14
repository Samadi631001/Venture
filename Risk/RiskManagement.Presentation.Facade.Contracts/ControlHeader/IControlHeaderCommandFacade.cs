using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlHeader;
namespace RiskManagement.Presentation.Facade.Contracts.ControlHeader;
public interface IControlHeaderCommandFacade
{
    Task<Result<Guid>> Create(CreateControlHeaderDto command);
    Task<Result<bool>> Edit(EditControlHeaderDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
