using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvEffectsList;
using RiskManagement.Infrastructure.Query.Contracts.EnvEffectsList;
using RiskManagement.Presentation.Facade.Contracts.EnvEffectsList;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvEffectsListController(IEnvEffectsListCommandFacade commandFacade, IEnvEffectsListQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvEffectsListWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvEffectsListDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvEffectsListWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvEffectsListDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvEffectsListDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvEffectsListRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvEffectsListListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvEffectsListRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvEffectsListDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvEffectsListRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvEffectsListComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
