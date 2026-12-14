using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormAccess;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormAccess;
using RiskManagement.Presentation.Facade.Contracts.RiskFormAccess;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskFormAccessController(IRiskFormAccessCommandFacade commandFacade, IRiskFormAccessQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskFormAccessWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskFormAccessDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskFormAccessWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskFormAccessDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskFormAccessDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskFormAccessRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskFormAccessListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskFormAccessRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskFormAccessDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskFormAccessRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskFormAccessComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
