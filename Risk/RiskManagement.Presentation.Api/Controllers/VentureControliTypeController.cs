using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliType;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliType;
using RiskManagement.Presentation.Facade.Contracts.VentureControliType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControliTypeController(IVentureControliTypeCommandFacade commandFacade, IVentureControliTypeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControliTypeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControliTypeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControliTypeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControliTypeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControliTypeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControliTypeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControliTypeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControliTypeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControliTypeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControliTypeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControliTypeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
