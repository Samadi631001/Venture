using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffects;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffects;
using RiskManagement.Presentation.Facade.Contracts.EnvEffects;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvEffectsController(IEnvEffectsCommandFacade commandFacade, IEnvEffectsQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvEffectsWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvEffectsDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvEffectsWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvEffectsDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvEffectsDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvEffectsRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvEffectsListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvEffectsRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvEffectsDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvEffectsRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvEffectsComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
