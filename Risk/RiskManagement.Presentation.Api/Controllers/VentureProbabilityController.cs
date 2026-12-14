using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
using RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
using RiskManagement.Presentation.Facade.Contracts.VentureProbability;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureProbabilityController(IVentureProbabilityCommandFacade commandFacade, IVentureProbabilityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureProbabilityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureProbabilityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureProbabilityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureProbabilityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureProbabilityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureProbabilityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureProbabilityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureProbabilityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureProbabilityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureProbabilityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureProbabilityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
