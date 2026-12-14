using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlType;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControlType;
public interface IVentureControlTypeCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControlTypeDto command);
    Task<Result<bool>> Edit(EditVentureControlTypeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
