using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvTemplateActivityController(IEnvTemplateActivityCommandFacade commandFacade, IEnvTemplateActivityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvTemplateActivityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvTemplateActivityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvTemplateActivityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvTemplateActivityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvTemplateActivityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvTemplateActivityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvTemplateActivityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvTemplateActivityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvTemplateActivityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
