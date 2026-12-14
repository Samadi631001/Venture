using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureControlStatusController(IVentureControlStatusCommandFacade commandFacade, IVentureControlStatusQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureControlStatusWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureControlStatusDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureControlStatusWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureControlStatusDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureControlStatusDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureControlStatusRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureControlStatusListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureControlStatusRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureControlStatusDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureControlStatusRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureControlStatusComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
