using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliState;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControliState;
public interface IVentureControliStateCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControliStateDto command);
    Task<Result<bool>> Edit(EditVentureControliStateDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
