using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskDetail;
using RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
using RiskManagement.Presentation.Facade.Contracts.RiskDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskDetailController(IRiskDetailCommandFacade commandFacade, IRiskDetailQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskDetailWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskDetailDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskDetailWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskDetailDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskDetailDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskDetailRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskDetailListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskDetailRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskDetailDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskDetailRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskDetailComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
