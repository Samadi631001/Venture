using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponse;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
using RiskManagement.Presentation.Facade.Contracts.VentureResponse;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureResponseController(IVentureResponseCommandFacade commandFacade, IVentureResponseQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureResponseWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureResponseDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureResponseWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureResponseDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureResponseDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureResponseRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureResponseListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureResponseRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureResponseDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureResponseRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureResponseComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
