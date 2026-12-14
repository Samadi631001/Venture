using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
namespace RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
public interface IVentureControlStatusCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureControlStatusDto command);
    Task<Result<bool>> Edit(EditVentureControlStatusDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
