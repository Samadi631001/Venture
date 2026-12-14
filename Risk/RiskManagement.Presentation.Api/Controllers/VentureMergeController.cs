using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureMerge;
using RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
using RiskManagement.Presentation.Facade.Contracts.VentureMerge;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureMergeController(IVentureMergeCommandFacade commandFacade, IVentureMergeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureMergeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureMergeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureMergeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureMergeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureMergeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureMergeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureMergeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureMergeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureMergeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureMergeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureMergeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
