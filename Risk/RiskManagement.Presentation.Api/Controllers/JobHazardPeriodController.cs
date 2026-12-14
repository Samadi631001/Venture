using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardPeriod;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;
using RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardPeriodController(IJobHazardPeriodCommandFacade commandFacade, IJobHazardPeriodQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardPeriodWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardPeriodDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardPeriodWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardPeriodDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardPeriodDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardPeriodRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardPeriodListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardPeriodRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardPeriodDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardPeriodRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardPeriodComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
