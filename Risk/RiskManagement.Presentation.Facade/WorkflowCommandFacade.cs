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
    public async Task<Result<Guid>> Create(CreateWorkflowDto command) =>
        await responsiveCommandBusAsync.Dispatch<CreateWorkflowDto, Result<Guid>>(command);

    [RequirePermission(Permissions.WorkflowRead)]
    public async Task<Result<bool>> MarkRead(Guid guid, long revision) =>
        await responsiveCommandBusAsync.Dispatch<MarkWorkflowReadDto, Result<bool>>(new MarkWorkflowReadDto { Guid = guid, Revision = revision });

    [RequirePermission(Permissions.WorkflowWrite)]
    public async Task<Result<Guid>> Process(ProcessWorkflowDto command) =>
        await responsiveCommandBusAsync.Dispatch<ProcessWorkflowDto, Result<Guid>>(command);
}
