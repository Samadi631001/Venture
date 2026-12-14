using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsDtl;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsDtl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvFeatureAndEffectsDtlController(IEnvFeatureAndEffectsDtlCommandFacade commandFacade, IEnvFeatureAndEffectsDtlQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsDtlDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvFeatureAndEffectsDtlDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvFeatureAndEffectsDtlListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvFeatureAndEffectsDtlDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvFeatureAndEffectsDtlRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvFeatureAndEffectsDtlComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
