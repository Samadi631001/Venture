using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsAnalysis;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardsAnalysisController(IJobHazardsAnalysisCommandFacade commandFacade, IJobHazardsAnalysisQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardsAnalysisWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardsAnalysisDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardsAnalysisWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardsAnalysisDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardsAnalysisDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardsAnalysisListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardsAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardsAnalysisRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardsAnalysisComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
