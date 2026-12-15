using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalEffectLink;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalEffectLink;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalEffectLinkController(IEnvironmentalEffectLinkCommandFacade commandFacade, IEnvironmentalEffectLinkQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalEffectLinkDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalEffectLinkWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalEffectLinkDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalEffectLinkDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalEffectLinkListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalEffectLinkDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalEffectLinkRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalEffectLinkComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
