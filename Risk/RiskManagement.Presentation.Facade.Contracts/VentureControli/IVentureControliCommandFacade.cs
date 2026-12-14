using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControli;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControli;
public interface IVentureControliCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControliDto command);
    Task<Result<bool>> Edit(EditVentureControliDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
