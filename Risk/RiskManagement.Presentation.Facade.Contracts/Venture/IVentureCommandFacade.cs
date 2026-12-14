using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
namespace RiskManagement.Presentation.Facade.Contracts.Venture;
public interface IVentureCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureDto command);
    Task<Result<bool>> Edit(EditVentureDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
