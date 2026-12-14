using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskActions;
using RiskManagement.Infrastructure.Query.Contracts.RiskActions;
using RiskManagement.Presentation.Facade.Contracts.RiskActions;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskActionsController(IRiskActionsCommandFacade commandFacade, IRiskActionsQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskActionsWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskActionsDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskActionsWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskActionsDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskActionsDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskActionsRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskActionsListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskActionsRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskActionsDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskActionsRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskActionsComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
