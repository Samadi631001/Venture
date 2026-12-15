using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalEffectController(IEnvironmentalEffectCommandFacade commandFacade, IEnvironmentalEffectQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalEffectWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalEffectDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalEffectWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalEffectDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalEffectDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalEffectRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalEffectListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalEffectRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalEffectDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalEffectRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalEffectComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
