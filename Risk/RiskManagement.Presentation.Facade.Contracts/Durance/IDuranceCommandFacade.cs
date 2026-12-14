using Epc.Company.Query;
using RiskManagement.Application.Contracts.Durance;
namespace RiskManagement.Presentation.Facade.Contracts.Durance;
public interface IDuranceCommandFacade
{
    Task<Result<Guid>> Create(CreateDuranceDto command);
    Task<Result<bool>> Edit(EditDuranceDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
