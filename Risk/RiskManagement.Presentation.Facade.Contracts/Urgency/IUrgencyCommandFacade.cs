using Epc.Company.Query;
using RiskManagement.Application.Contracts.Urgency;
namespace RiskManagement.Presentation.Facade.Contracts.Urgency;
public interface IUrgencyCommandFacade
{
    Task<Result<Guid>> Create(CreateUrgencyDto command);
    Task<Result<bool>> Edit(EditUrgencyDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
