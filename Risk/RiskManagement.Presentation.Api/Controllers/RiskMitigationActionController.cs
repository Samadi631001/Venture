using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMitigationAction;
using RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;
using RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskMitigationActionController(IRiskMitigationActionCommandFacade commandFacade, IRiskMitigationActionQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskMitigationActionWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskMitigationActionDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskMitigationActionWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskMitigationActionDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskMitigationActionDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskMitigationActionListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskMitigationActionDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskMitigationActionRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskMitigationActionComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
