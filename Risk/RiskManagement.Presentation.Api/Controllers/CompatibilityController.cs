using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
using RiskManagement.Presentation.Facade.Contracts.Compatibility;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class CompatibilityController(ICompatibilityCommandFacade commandFacade, ICompatibilityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.CompatibilityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateCompatibilityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.CompatibilityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditCompatibilityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.CompatibilityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.CompatibilityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<CompatibilityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.CompatibilityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<CompatibilityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.CompatibilityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<CompatibilityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
