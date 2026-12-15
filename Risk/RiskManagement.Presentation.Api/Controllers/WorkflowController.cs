using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Workflow;
using RiskManagement.Infrastructure.Query.Contracts.Workflow;
using RiskManagement.Presentation.Facade.Contracts.Workflow;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkflowController(IWorkflowCommandFacade commandFacade, IWorkflowQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.WorkflowWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateWorkflowDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.WorkflowRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<WorkflowListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.WorkflowRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<WorkflowDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.WorkflowRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<WorkflowComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();

        [RequirePermission(Permissions.WorkflowRead)]
        [HttpPost("MarkRead/{guid:guid}")]
        public async Task<Result<bool>> MarkRead(Guid guid, long revision) =>
            await commandFacade.MarkRead(guid, revision);

        [RequirePermission(Permissions.WorkflowWrite)]
        [HttpPost("Process")]
        public async Task<Result<Guid>> Process([FromBody] ProcessWorkflowDto command) =>
            await commandFacade.Process(command);

        [RequirePermission(Permissions.WorkflowRead)]
        [HttpGet("Status/{kind}/{guid:guid}")]
        public async Task<Result<WorkflowStatusDto>> Status(string kind, Guid guid) =>
            await queryFacade.Status(new(kind,guid));
    }
}
