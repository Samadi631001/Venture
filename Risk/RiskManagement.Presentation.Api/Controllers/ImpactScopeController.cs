using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImpactScope;
using RiskManagement.Infrastructure.Query.Contracts.ImpactScope;
using RiskManagement.Presentation.Facade.Contracts.ImpactScope;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImpactScopeController(IImpactScopeCommandFacade commandFacade, IImpactScopeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ImpactScopeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateImpactScopeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ImpactScopeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditImpactScopeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ImpactScopeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ImpactScopeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ImpactScopeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ImpactScopeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ImpactScopeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ImpactScopeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ImpactScopeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
