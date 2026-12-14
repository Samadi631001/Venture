using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlType;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControlTypeController(IVentureControlTypeCommandFacade commandFacade, IVentureControlTypeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControlTypeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControlTypeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControlTypeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControlTypeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControlTypeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControlTypeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControlTypeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControlTypeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControlTypeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControlTypeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControlTypeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
