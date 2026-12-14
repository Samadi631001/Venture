using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentityComManage;
using RiskManagement.Infrastructure.Query.Contracts.IdentityComManage;
using RiskManagement.Presentation.Facade.Contracts.IdentityComManage;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IdentityComManageController(IIdentityComManageCommandFacade commandFacade, IIdentityComManageQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IdentityComManageWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIdentityComManageDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IdentityComManageWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIdentityComManageDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IdentityComManageDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IdentityComManageRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IdentityComManageListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IdentityComManageRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IdentityComManageDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IdentityComManageRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IdentityComManageComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
