using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardFactor;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;
using RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class JobHazardFactorController(IJobHazardFactorCommandFacade commandFacade, IJobHazardFactorQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.JobHazardFactorWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateJobHazardFactorDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.JobHazardFactorWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditJobHazardFactorDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.JobHazardFactorDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.JobHazardFactorRead)]
    [HttpGet("GetList")]
    public Task<Result<List<JobHazardFactorListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.JobHazardFactorRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<JobHazardFactorDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.JobHazardFactorRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<JobHazardFactorComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
