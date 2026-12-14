using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAgent;
namespace RiskManagement.Presentation.Facade.Contracts.VentureAgent;
public interface IVentureAgentCommandFacade
{
    Task<Result<Guid>> Create(CreateVentureAgentDto command);
    Task<Result<bool>> Edit(EditVentureAgentDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
