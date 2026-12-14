using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControl;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControl;
public interface IVentureControlCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControlDto command);
    Task<Result<bool>> Edit(EditVentureControlDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
