using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Strategy;
using RiskManagement.Infrastructure.Query.Contracts.Strategy;
using RiskManagement.Presentation.Facade.Contracts.Strategy;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class StrategyController(IStrategyCommandFacade commandFacade, IStrategyQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.StrategyWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateStrategyDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.StrategyWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditStrategyDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.StrategyDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.StrategyRead)]
    [HttpGet("GetList")]
    public Task<Result<List<StrategyListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.StrategyRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<StrategyDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.StrategyRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<StrategyComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
