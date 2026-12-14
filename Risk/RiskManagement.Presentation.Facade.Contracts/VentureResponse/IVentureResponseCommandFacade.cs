using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponse;
namespace RiskManagement.Presentation.Facade.Contracts.VentureResponse;
public interface IVentureResponseCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureResponseDto command);
    Task<Result<bool>> Edit(EditVentureResponseDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
