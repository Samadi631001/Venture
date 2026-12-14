using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ForceRisk;
using RiskManagement.Infrastructure.Query.Contracts.ForceRisk;
using RiskManagement.Presentation.Facade.Contracts.ForceRisk;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ForceRiskController(IForceRiskCommandFacade commandFacade, IForceRiskQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ForceRiskWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateForceRiskDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ForceRiskWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditForceRiskDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ForceRiskDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ForceRiskRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ForceRiskListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ForceRiskRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ForceRiskDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ForceRiskRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ForceRiskComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
