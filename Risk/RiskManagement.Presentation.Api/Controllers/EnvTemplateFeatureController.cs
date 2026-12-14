using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateFeature;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateFeature;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateFeature;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvTemplateFeatureController(IEnvTemplateFeatureCommandFacade commandFacade, IEnvTemplateFeatureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvTemplateFeatureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvTemplateFeatureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvTemplateFeatureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvTemplateFeatureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvTemplateFeatureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvTemplateFeatureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvTemplateFeatureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvTemplateFeatureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvTemplateFeatureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
