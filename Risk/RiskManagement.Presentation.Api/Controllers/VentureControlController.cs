using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControl;
using RiskManagement.Infrastructure.Query.Contracts.VentureControl;
using RiskManagement.Presentation.Facade.Contracts.VentureControl;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureControlController(IVentureControlCommandFacade commandFacade, IVentureControlQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureControlWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureControlDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureControlWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureControlDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureControlDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureControlRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureControlListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureControlRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureControlDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureControlRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureControlComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
