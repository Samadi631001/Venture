using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.QFeatureEffects;
using RiskManagement.Infrastructure.Query.Contracts.QFeatureEffects;
using RiskManagement.Presentation.Facade.Contracts.QFeatureEffects;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class QFeatureEffectsController(IQFeatureEffectsCommandFacade commandFacade, IQFeatureEffectsQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.QFeatureEffectsWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateQFeatureEffectsDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.QFeatureEffectsWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditQFeatureEffectsDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.QFeatureEffectsDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.QFeatureEffectsRead)]
    [HttpGet("GetList")]
    public Task<Result<List<QFeatureEffectsListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.QFeatureEffectsRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<QFeatureEffectsDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.QFeatureEffectsRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<QFeatureEffectsComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
