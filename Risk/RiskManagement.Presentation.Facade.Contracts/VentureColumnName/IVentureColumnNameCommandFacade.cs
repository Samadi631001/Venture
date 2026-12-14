using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumnName;
namespace RiskManagement.Presentation.Facade.Contracts.VentureColumnName;
public interface IVentureColumnNameCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureColumnNameDto command);
    Task<Result<bool>> Edit(EditVentureColumnNameDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
