using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Infrastructure.Query.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureController(IVentureCommandFacade commandFacade, IVentureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
