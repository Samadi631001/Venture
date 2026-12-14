using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvActivityController(IEnvActivityCommandFacade commandFacade, IEnvActivityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvActivityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvActivityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvActivityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvActivityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvActivityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvActivityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvActivityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvActivityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvActivityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvActivityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvActivityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
