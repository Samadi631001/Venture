using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Urgency;
using RiskManagement.Infrastructure.Query.Contracts.Urgency;
using RiskManagement.Presentation.Facade.Contracts.Urgency;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UrgencyController(IUrgencyCommandFacade commandFacade, IUrgencyQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.UrgencyWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateUrgencyDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.UrgencyWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditUrgencyDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.UrgencyDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.UrgencyRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<UrgencyListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.UrgencyRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<UrgencyDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.UrgencyRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<UrgencyComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
