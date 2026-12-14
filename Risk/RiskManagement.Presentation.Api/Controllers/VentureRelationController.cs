using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureRelation;
using RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
using RiskManagement.Presentation.Facade.Contracts.VentureRelation;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureRelationController(IVentureRelationCommandFacade commandFacade, IVentureRelationQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureRelationWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureRelationDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureRelationWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureRelationDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureRelationDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureRelationRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureRelationListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureRelationRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureRelationDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureRelationRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureRelationComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
