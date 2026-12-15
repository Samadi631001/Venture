using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Consequence;
using RiskManagement.Infrastructure.Query.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConsequenceController(IConsequenceCommandFacade commandFacade, IConsequenceQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ConsequenceWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateConsequenceDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ConsequenceWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditConsequenceDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ConsequenceDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ConsequenceRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ConsequenceListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ConsequenceRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ConsequenceDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ConsequenceRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ConsequenceComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
