using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumnName;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumnName;
using RiskManagement.Presentation.Facade.Contracts.VentureColumnName;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureColumnNameController(IVentureColumnNameCommandFacade commandFacade, IVentureColumnNameQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureColumnNameWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureColumnNameDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureColumnNameWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureColumnNameDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureColumnNameDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureColumnNameRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureColumnNameListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureColumnNameRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureColumnNameDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureColumnNameRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureColumnNameComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
