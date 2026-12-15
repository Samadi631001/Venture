using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskSeverity;
using RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;
using RiskManagement.Presentation.Facade.Contracts.RiskSeverity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskSeverityController(IRiskSeverityCommandFacade commandFacade, IRiskSeverityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskSeverityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskSeverityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskSeverityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskSeverityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskSeverityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskSeverityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskSeverityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskSeverityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskSeverityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskSeverityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskSeverityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
