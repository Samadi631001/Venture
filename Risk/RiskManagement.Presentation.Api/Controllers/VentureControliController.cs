using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControli;
using RiskManagement.Infrastructure.Query.Contracts.VentureControli;
using RiskManagement.Presentation.Facade.Contracts.VentureControli;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControliController(IVentureControliCommandFacade commandFacade, IVentureControliQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControliWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControliDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControliWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControliDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControliDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControliRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControliListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControliRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControliDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControliRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControliComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
