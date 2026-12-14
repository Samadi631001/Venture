using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureAndEffectsHdr;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureAndEffectsHdr;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvFeatureAndEffectsHdrController(IEnvFeatureAndEffectsHdrCommandFacade commandFacade, IEnvFeatureAndEffectsHdrQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvFeatureAndEffectsHdrDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvFeatureAndEffectsHdrDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvFeatureAndEffectsHdrListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvFeatureAndEffectsHdrDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvFeatureAndEffectsHdrRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvFeatureAndEffectsHdrComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
