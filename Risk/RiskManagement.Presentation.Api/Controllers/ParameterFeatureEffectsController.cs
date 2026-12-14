using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ParameterFeatureEffects;
using RiskManagement.Infrastructure.Query.Contracts.ParameterFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.ParameterFeatureEffects;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ParameterFeatureEffectsController(IParameterFeatureEffectsCommandFacade commandFacade, IParameterFeatureEffectsQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ParameterFeatureEffectsWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateParameterFeatureEffectsDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ParameterFeatureEffectsWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditParameterFeatureEffectsDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ParameterFeatureEffectsDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ParameterFeatureEffectsListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ParameterFeatureEffectsDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ParameterFeatureEffectsRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ParameterFeatureEffectsComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
