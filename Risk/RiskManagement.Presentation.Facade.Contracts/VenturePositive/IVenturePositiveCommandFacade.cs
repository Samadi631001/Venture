using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositive;
namespace RiskManagement.Presentation.Facade.Contracts.VenturePositive;
public interface IVenturePositiveCommandFacade
{
    Task<Result<Guid>> Create(CreateVenturePositiveDto command);
    Task<Result<bool>> Edit(EditVenturePositiveDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
