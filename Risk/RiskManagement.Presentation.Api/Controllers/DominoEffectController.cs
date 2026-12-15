using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DominoEffect;
using RiskManagement.Infrastructure.Query.Contracts.DominoEffect;
using RiskManagement.Presentation.Facade.Contracts.DominoEffect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DominoEffectController(IDominoEffectCommandFacade commandFacade, IDominoEffectQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.DominoEffectWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateDominoEffectDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.DominoEffectWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditDominoEffectDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.DominoEffectDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.DominoEffectRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<DominoEffectListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.DominoEffectRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<DominoEffectDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.DominoEffectRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<DominoEffectComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
