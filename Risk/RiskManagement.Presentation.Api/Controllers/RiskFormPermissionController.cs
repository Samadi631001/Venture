using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormPermission;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;
using RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskFormPermissionController(IRiskFormPermissionCommandFacade commandFacade, IRiskFormPermissionQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskFormPermissionWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskFormPermissionDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskFormPermissionWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskFormPermissionDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskFormPermissionDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskFormPermissionRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskFormPermissionListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskFormPermissionRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskFormPermissionDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskFormPermissionRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskFormPermissionComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
