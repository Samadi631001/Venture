using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskControl;
using RiskManagement.Infrastructure.Query.Contracts.RiskControl;
using RiskManagement.Presentation.Facade.Contracts.RiskControl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskControlController(IRiskControlCommandFacade commandFacade, IRiskControlQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskControlWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskControlDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskControlWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskControlDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskControlDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskControlRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskControlListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskControlRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskControlDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskControlRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskControlComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
