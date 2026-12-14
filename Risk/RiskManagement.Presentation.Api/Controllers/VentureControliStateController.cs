using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControliState;
using RiskManagement.Infrastructure.Query.Contracts.VentureControliState;
using RiskManagement.Presentation.Facade.Contracts.VentureControliState;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControliStateController(IVentureControliStateCommandFacade commandFacade, IVentureControliStateQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControliStateWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControliStateDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControliStateWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControliStateDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControliStateDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControliStateRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControliStateListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControliStateRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControliStateDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControliStateRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControliStateComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
