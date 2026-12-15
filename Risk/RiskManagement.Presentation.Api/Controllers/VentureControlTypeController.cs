using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureControlType;
using RiskManagement.Infrastructure.Query.Contracts.VentureControlType;
using RiskManagement.Presentation.Facade.Contracts.VentureControlType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureControlTypeController(IVentureControlTypeCommandFacade commandFacade, IVentureControlTypeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureControlTypeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureControlTypeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureControlTypeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureControlTypeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureControlTypeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureControlTypeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureControlTypeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureControlTypeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureControlTypeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureControlTypeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureControlTypeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
