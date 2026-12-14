using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityHeader;
using RiskManagement.Infrastructure.Query.Contracts.IdentityHeader;
using RiskManagement.Presentation.Facade.Contracts.IdentityHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IdentityHeaderController(IIdentityHeaderCommandFacade commandFacade, IIdentityHeaderQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IdentityHeaderWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIdentityHeaderDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IdentityHeaderWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIdentityHeaderDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IdentityHeaderDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IdentityHeaderRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IdentityHeaderListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IdentityHeaderRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IdentityHeaderDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IdentityHeaderRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IdentityHeaderComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
