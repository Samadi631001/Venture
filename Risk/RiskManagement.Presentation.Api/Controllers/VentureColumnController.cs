using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureColumn;
using RiskManagement.Infrastructure.Query.Contracts.VentureColumn;
using RiskManagement.Presentation.Facade.Contracts.VentureColumn;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureColumnController(IVentureColumnCommandFacade commandFacade, IVentureColumnQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureColumnWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureColumnDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureColumnWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureColumnDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureColumnDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureColumnRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureColumnListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureColumnRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureColumnDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureColumnRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureColumnComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
