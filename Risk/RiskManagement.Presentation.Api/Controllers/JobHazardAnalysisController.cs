using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;
using RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardAnalysisController(IJobHazardAnalysisCommandFacade commandFacade, IJobHazardAnalysisQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardAnalysisWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardAnalysisDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardAnalysisWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardAnalysisDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardAnalysisDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardAnalysisListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardAnalysisRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardAnalysisComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
