using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
using RiskManagement.Presentation.Facade.Contracts.RiskControl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskControlController(IRiskControlCommandFacade commandFacade, IRiskControlQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskControlWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskControlDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskControlWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskControlDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskControlDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskControlRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskControlListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskControlRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskControlDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskControlRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskControlComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
