using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAgent;
using RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
using RiskManagement.Presentation.Facade.Contracts.VentureAgent;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureAgentController(IVentureAgentCommandFacade commandFacade, IVentureAgentQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureAgentWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureAgentDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureAgentWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureAgentDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureAgentDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureAgentRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureAgentListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureAgentRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureAgentDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureAgentRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureAgentComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
