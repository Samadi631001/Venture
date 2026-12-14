using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskSeverity;
using RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;
using RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskSeverityController(IRiskSeverityCommandFacade commandFacade, IRiskSeverityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskSeverityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskSeverityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskSeverityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskSeverityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskSeverityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskSeverityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskSeverityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskSeverityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskSeverityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskSeverityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskSeverityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
