using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskTypeInside;
using RiskManagement.Infrastructure.Query.Contracts.RiskTypeInside;
using RiskManagement.Presentation.Facade.Contracts.RiskTypeInside;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskTypeInsideController(IRiskTypeInsideCommandFacade commandFacade, IRiskTypeInsideQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskTypeInsideWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskTypeInsideDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskTypeInsideWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskTypeInsideDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskTypeInsideDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskTypeInsideRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskTypeInsideListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskTypeInsideRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskTypeInsideDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskTypeInsideRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskTypeInsideComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
