using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumn;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureColumnController(IVentureColumnCommandFacade commandFacade, IVentureColumnQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureColumnWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureColumnDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureColumnWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureColumnDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureColumnDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureColumnRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureColumnListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureColumnRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureColumnDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureColumnRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureColumnComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
