using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Urgency;
using RiskManagement.Infrastructure.Query.Contracts.Urgency;
using RiskManagement.Presentation.Facade.Contracts.Urgency;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class UrgencyController(IUrgencyCommandFacade commandFacade, IUrgencyQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.UrgencyWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateUrgencyDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.UrgencyWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditUrgencyDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.UrgencyDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.UrgencyRead)]
    [HttpGet("GetList")]
    public Task<Result<List<UrgencyListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.UrgencyRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<UrgencyDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.UrgencyRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<UrgencyComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
