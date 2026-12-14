using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalTemplateAspectController(IEnvironmentalTemplateAspectCommandFacade commandFacade, IEnvironmentalTemplateAspectQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalTemplateAspectDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalTemplateAspectDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalTemplateAspectListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalTemplateAspectDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalTemplateAspectComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
