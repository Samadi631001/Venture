using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAgent;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAgent;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAgent;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardsAgentController(IJobHazardsAgentCommandFacade commandFacade, IJobHazardsAgentQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardsAgentWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardsAgentDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardsAgentWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardsAgentDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardsAgentDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardsAgentRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardsAgentListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardsAgentRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardsAgentDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardsAgentRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardsAgentComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
