using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeature;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeature;
using RiskManagement.Presentation.Facade.Contracts.EnvFeature;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvFeatureController(IEnvFeatureCommandFacade commandFacade, IEnvFeatureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvFeatureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvFeatureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvFeatureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvFeatureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvFeatureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvFeatureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvFeatureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvFeatureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvFeatureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvFeatureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvFeatureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
