using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
namespace RiskManagement.Presentation.Facade.Contracts.Workflow;
public interface IWorkflowCommandFacade
{
    Task<Result<Guid>> Create(CreateWorkflowDto command);

    Task<Result<bool>> MarkRead(Guid guid, long revision);
    Task<Result<Guid>> Process(ProcessWorkflowDto command);
}
