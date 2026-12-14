using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationOfficeVenture;
using RiskManagement.Infrastructure.Query.Contracts.RelationOfficeVenture;
using RiskManagement.Presentation.Facade.Contracts.RelationOfficeVenture;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RelationOfficeVentureController(IRelationOfficeVentureCommandFacade commandFacade, IRelationOfficeVentureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RelationOfficeVentureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRelationOfficeVentureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RelationOfficeVentureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRelationOfficeVentureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RelationOfficeVentureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RelationOfficeVentureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RelationOfficeVentureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RelationOfficeVentureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RelationOfficeVentureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
