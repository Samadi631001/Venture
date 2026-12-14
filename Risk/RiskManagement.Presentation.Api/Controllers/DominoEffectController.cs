using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoEffect;
using RiskManagement.Infrastructure.Query.Contracts.DominoEffect;
using RiskManagement.Presentation.Facade.Contracts.DominoEffect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DominoEffectController(IDominoEffectCommandFacade commandFacade, IDominoEffectQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.DominoEffectWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateDominoEffectDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.DominoEffectWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditDominoEffectDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.DominoEffectDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.DominoEffectRead)]
    [HttpGet("GetList")]
    public Task<Result<List<DominoEffectListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.DominoEffectRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<DominoEffectDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.DominoEffectRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<DominoEffectComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
