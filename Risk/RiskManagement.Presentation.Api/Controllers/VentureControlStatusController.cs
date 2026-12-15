using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlStatus;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;
using RiskManagement.Presentation.Facade.Contracts.VentureControlStatus;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureControlStatusController(IVentureControlStatusCommandFacade commandFacade, IVentureControlStatusQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureControlStatusWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureControlStatusDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureControlStatusWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureControlStatusDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureControlStatusDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureControlStatusRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureControlStatusListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureControlStatusRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureControlStatusDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureControlStatusRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureControlStatusComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
