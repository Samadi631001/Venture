using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibility;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibility;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureResponsibilityController(IVentureResponsibilityCommandFacade commandFacade, IVentureResponsibilityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureResponsibilityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureResponsibilityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureResponsibilityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureResponsibilityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureResponsibilityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureResponsibilityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureResponsibilityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureResponsibilityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureResponsibilityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
