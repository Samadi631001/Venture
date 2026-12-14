using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePeriod;
using RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
using RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VenturePeriodController(IVenturePeriodCommandFacade commandFacade, IVenturePeriodQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VenturePeriodWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVenturePeriodDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VenturePeriodWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVenturePeriodDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VenturePeriodDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VenturePeriodRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VenturePeriodListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VenturePeriodRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VenturePeriodDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VenturePeriodRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VenturePeriodComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
