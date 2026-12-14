using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazard;
using RiskManagement.Infrastructure.Query.Contracts.JobHazard;
using RiskManagement.Presentation.Facade.Contracts.JobHazard;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardController(IJobHazardCommandFacade commandFacade, IJobHazardQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
