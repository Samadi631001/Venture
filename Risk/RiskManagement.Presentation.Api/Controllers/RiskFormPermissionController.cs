using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskFormPermission;
using RiskManagement.Infrastructure.Query.Contracts.RiskFormPermission;
using RiskManagement.Presentation.Facade.Contracts.RiskFormPermission;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskFormPermissionController(IRiskFormPermissionCommandFacade commandFacade, IRiskFormPermissionQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskFormPermissionWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskFormPermissionDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskFormPermissionWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskFormPermissionDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskFormPermissionDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskFormPermissionRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskFormPermissionListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskFormPermissionRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskFormPermissionDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskFormPermissionRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskFormPermissionComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
