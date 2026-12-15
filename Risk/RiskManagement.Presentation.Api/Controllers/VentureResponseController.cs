using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponse;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponse;
using RiskManagement.Presentation.Facade.Contracts.VentureResponse;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureResponseController(IVentureResponseCommandFacade commandFacade, IVentureResponseQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureResponseWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureResponseDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureResponseWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureResponseDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureResponseDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureResponseRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureResponseListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureResponseRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureResponseDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureResponseRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureResponseComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
