using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliType;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControliType;
public interface IVentureControliTypeCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControliTypeDto command);
    Task<Result<bool>> Edit(EditVentureControliTypeDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
