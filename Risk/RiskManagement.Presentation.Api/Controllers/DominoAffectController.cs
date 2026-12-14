using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoAffect;
using RiskManagement.Infrastructure.Query.Contracts.DominoAffect;
using RiskManagement.Presentation.Facade.Contracts.DominoAffect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DominoAffectController(IDominoAffectCommandFacade commandFacade, IDominoAffectQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.DominoAffectWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateDominoAffectDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.DominoAffectWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditDominoAffectDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.DominoAffectDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.DominoAffectRead)]
    [HttpGet("GetList")]
    public Task<Result<List<DominoAffectListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.DominoAffectRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<DominoAffectDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.DominoAffectRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<DominoAffectComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
