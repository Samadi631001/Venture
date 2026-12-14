using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessPeriod;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
public interface IProcessPeriodCommandFacade
{
    Task<Result<Guid>> Create(CreateProcessPeriodDto command);
    Task<Result<bool>> Edit(EditProcessPeriodDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
