using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
using RiskManagement.Infrastructure.Query.Contracts.Workflow;
using RiskManagement.Presentation.Facade.Contracts.Workflow;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class WorkflowController(IWorkflowCommandFacade commandFacade, IWorkflowQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.WorkflowWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateWorkflowDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.WorkflowRead)]
    [HttpGet("GetList")]
    public Task<Result<List<WorkflowListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.WorkflowRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<WorkflowDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.WorkflowRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<WorkflowComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

    [RequirePermission(Permissions.WorkflowRead)]
    [HttpPost("MarkRead/{guid:guid}")]
    public Task<Result<bool>> MarkRead(Guid guid, long revision) =>
        commandFacade.MarkRead(guid, revision);

    [RequirePermission(Permissions.WorkflowWrite)]
    [HttpPost("Process")]
    public Task<Result<Guid>> Process(ProcessWorkflowDto command) => commandFacade.Process(command);

    [RequirePermission(Permissions.WorkflowRead)]
    [HttpGet("Status/{kind}/{guid:guid}")]
    public Task<Result<WorkflowStatusDto>> Status(string kind, Guid guid) =>
        queryFacade.Status(new(kind,guid));
}
