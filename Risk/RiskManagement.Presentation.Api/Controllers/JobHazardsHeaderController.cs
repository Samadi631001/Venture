using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsHeader;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsHeader;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardsHeaderController(IJobHazardsHeaderCommandFacade commandFacade, IJobHazardsHeaderQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardsHeaderWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardsHeaderDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardsHeaderWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardsHeaderDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardsHeaderDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardsHeaderListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardsHeaderDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardsHeaderRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardsHeaderComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
