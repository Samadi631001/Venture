using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumn;
namespace RiskManagement.Presentation.Facade.Contracts.VentureColumn;
public interface IVentureColumnCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureColumnDto command);
    Task<Result<bool>> Edit(EditVentureColumnDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
