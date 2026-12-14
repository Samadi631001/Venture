using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RelationPersVenture;
using RiskManagement.Infrastructure.Query.Contracts.RelationPersVenture;
using RiskManagement.Presentation.Facade.Contracts.RelationPersVenture;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RelationPersVentureController(IRelationPersVentureCommandFacade commandFacade, IRelationPersVentureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RelationPersVentureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRelationPersVentureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RelationPersVentureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RelationPersVentureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RelationPersVentureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RelationPersVentureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RelationPersVentureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RelationPersVentureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RelationPersVentureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
