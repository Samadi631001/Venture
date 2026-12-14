using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffectLink;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalEffectLinkController(IEnvironmentalEffectLinkCommandFacade commandFacade, IEnvironmentalEffectLinkQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalEffectLinkDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalEffectLinkDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalEffectLinkDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalEffectLinkListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalEffectLinkDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalEffectLinkComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
