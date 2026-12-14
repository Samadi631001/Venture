using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControl;
using RiskManagement.Infrastructure.Query.Contracts.VentureControl;
using RiskManagement.Presentation.Facade.Contracts.VentureControl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControlController(IVentureControlCommandFacade commandFacade, IVentureControlQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControlWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControlDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControlWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControlDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControlDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControlRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControlListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControlRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControlDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControlRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControlComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
