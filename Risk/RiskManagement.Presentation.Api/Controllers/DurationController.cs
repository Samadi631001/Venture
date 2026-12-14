using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Duration;
using RiskManagement.Infrastructure.Query.Contracts.Duration;
using RiskManagement.Presentation.Facade.Contracts.Duration;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DurationController(IDurationCommandFacade commandFacade, IDurationQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.DurationWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateDurationDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.DurationWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditDurationDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.DurationDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.DurationRead)]
    [HttpGet("GetList")]
    public Task<Result<List<DurationListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.DurationRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<DurationDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.DurationRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<DurationComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
