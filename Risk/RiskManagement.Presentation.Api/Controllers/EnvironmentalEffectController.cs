using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalEffectController(IEnvironmentalEffectCommandFacade commandFacade, IEnvironmentalEffectQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalEffectWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalEffectDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalEffectWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalEffectDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalEffectDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalEffectLinkDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalEffectDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalEffectRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalEffectComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
