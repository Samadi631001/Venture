using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalTemplateActivityController(IEnvironmentalTemplateActivityCommandFacade commandFacade, IEnvironmentalTemplateActivityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalTemplateActivityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalTemplateActivityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalTemplateActivityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalTemplateActivityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalTemplateActivityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
