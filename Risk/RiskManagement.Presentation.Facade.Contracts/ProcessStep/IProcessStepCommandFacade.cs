using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessStep;
namespace RiskManagement.Presentation.Facade.Contracts.ProcessStep;
public interface IProcessStepCommandFacade
{
    Task<Result<Guid>> Create(CreateProcessStepDto command);
    Task<Result<bool>> Edit(EditProcessStepDto command);
    Task<Result<bool>> Delete(Guid guid, long revision);
}
