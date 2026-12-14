using Epc.Company.Query;
using RiskManagement.Application.Contracts.Approach;
namespace RiskManagement.Presentation.Facade.Contracts.Approach;
public interface IApproachCommandFacade
{
    Task<Result<Guid>> Create(CreateApproachDto command);
    Task<Result<bool>> Edit(EditApproachDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
