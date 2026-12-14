using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskStrategy;
using RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;
using RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskStrategyController(IRiskStrategyCommandFacade commandFacade, IRiskStrategyQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskStrategyWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskStrategyDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskStrategyWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskStrategyDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskStrategyDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskStrategyRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskStrategyListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskStrategyRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskStrategyDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskStrategyRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskStrategyComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
