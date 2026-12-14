using Epc.Company.Query;
using RiskManagement.Application.Contracts.Duration;
namespace RiskManagement.Presentation.Facade.Contracts.Duration;
public interface IDurationCommandFacade
{
    Task<Result<Guid>> Create(CreateDurationDto command);
    Task<Result<bool>> Edit(EditDurationDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
