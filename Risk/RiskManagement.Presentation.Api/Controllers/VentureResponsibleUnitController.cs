using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibleUnit;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureResponsibleUnitController(IVentureResponsibleUnitCommandFacade commandFacade, IVentureResponsibleUnitQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureResponsibleUnitDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureResponsibleUnitDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureResponsibleUnitDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureResponsibleUnitListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureResponsibleUnitDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureResponsibleUnitRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureResponsibleUnitComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
