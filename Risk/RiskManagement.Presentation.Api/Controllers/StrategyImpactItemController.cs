using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.StrategyImpactItem;
using RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;
using RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class StrategyImpactItemController(IStrategyImpactItemCommandFacade commandFacade, IStrategyImpactItemQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.StrategyImpactItemWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateStrategyImpactItemDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.StrategyImpactItemWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditStrategyImpactItemDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.StrategyImpactItemDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    [HttpGet("GetList")]
    public Task<Result<List<StrategyImpactItemListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<StrategyImpactItemDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.StrategyImpactItemRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<StrategyImpactItemComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
