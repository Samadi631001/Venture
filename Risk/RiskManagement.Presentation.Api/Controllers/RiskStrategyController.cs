using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskStrategy;
using RiskManagement.Infrastructure.Query.Contracts.RiskStrategy;
using RiskManagement.Presentation.Facade.Contracts.RiskStrategy;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskStrategyController(IRiskStrategyCommandFacade commandFacade, IRiskStrategyQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskStrategyWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskStrategyDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskStrategyWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskStrategyDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskStrategyDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskStrategyRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskStrategyListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskStrategyRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskStrategyDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskStrategyRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskStrategyComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
