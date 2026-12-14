using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
using RiskManagement.Presentation.Facade.Contracts.Security;
using RiskManagement.Presentation.Facade.Contracts.Workflow;
using Epc.Application.Command;
namespace RiskManagement.Presentation.Facade.Command;
public class WorkflowCommandFacade(IResponsiveCommandBusAsync responsiveCommandBusAsync) : IWorkflowCommandFacade
{
    [RequirePermission(Permissions.WorkflowWrite)]
    public Task<Result<Guid>> Create(CreateWorkflowDto command) =>
        responsiveCommandBusAsync.Dispatch<CreateWorkflowDto, Result<Guid>>(command);

    [RequirePermission(Permissions.WorkflowRead)]
    public Task<Result<bool>> MarkRead(Guid guid, long revision) =>
        responsiveCommandBusAsync.Dispatch<MarkWorkflowReadDto, Result<bool>>(new MarkWorkflowReadDto { Guid = guid, Revision = revision });

    [RequirePermission(Permissions.WorkflowWrite)]
    public Task<Result<Guid>> Process(ProcessWorkflowDto command) =>
        responsiveCommandBusAsync.Dispatch<ProcessWorkflowDto, Result<Guid>>(command);
}
