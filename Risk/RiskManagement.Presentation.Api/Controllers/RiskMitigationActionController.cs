using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMitigationAction;
using RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;
using RiskManagement.Presentation.Facade.Contracts.RiskMitigationAction;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskMitigationActionController(IRiskMitigationActionCommandFacade commandFacade, IRiskMitigationActionQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskMitigationActionWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskMitigationActionDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskMitigationActionWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskMitigationActionDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskMitigationActionDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskMitigationActionRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskMitigationActionListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskMitigationActionRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskMitigationActionDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskMitigationActionRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskMitigationActionComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
