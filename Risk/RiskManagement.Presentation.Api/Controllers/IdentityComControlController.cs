using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComControl;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComControl;
using RiskManagement.Presentation.Facade.Contracts.IdentityComControl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IdentityComControlController(IIdentityComControlCommandFacade commandFacade, IIdentityComControlQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IdentityComControlWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIdentityComControlDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IdentityComControlWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIdentityComControlDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IdentityComControlDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IdentityComControlRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IdentityComControlListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IdentityComControlRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IdentityComControlDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IdentityComControlRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IdentityComControlComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
