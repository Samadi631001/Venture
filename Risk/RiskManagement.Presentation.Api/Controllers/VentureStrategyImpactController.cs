using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureStrategyImpact;
using RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
using RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureStrategyImpactController(IVentureStrategyImpactCommandFacade commandFacade, IVentureStrategyImpactQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureStrategyImpactWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureStrategyImpactDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureStrategyImpactWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureStrategyImpactDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureStrategyImpactDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureStrategyImpactRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureStrategyImpactListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureStrategyImpactRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureStrategyImpactDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureStrategyImpactRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureStrategyImpactComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
