using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardsPeriod;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardsPeriod;
using RiskManagement.Presentation.Facade.Contracts.JobHazardsPeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardsPeriodController(IJobHazardsPeriodCommandFacade commandFacade, IJobHazardsPeriodQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardsPeriodWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardsPeriodDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardsPeriodWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardsPeriodDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardsPeriodDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardsPeriodListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardsPeriodDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardsPeriodRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardsPeriodComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
