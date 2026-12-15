using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.StrategyImpactItem;
using RiskManagement.Infrastructure.Query.Contracts.StrategyImpactItem;
using RiskManagement.Presentation.Facade.Contracts.StrategyImpactItem;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StrategyImpactItemController(IStrategyImpactItemCommandFacade commandFacade, IStrategyImpactItemQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.StrategyImpactItemWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateStrategyImpactItemDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.StrategyImpactItemWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditStrategyImpactItemDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.StrategyImpactItemDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.StrategyImpactItemRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<StrategyImpactItemListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.StrategyImpactItemRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<StrategyImpactItemDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.StrategyImpactItemRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<StrategyImpactItemComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
