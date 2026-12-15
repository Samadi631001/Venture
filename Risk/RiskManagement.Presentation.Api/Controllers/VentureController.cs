using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Venture;
using RiskManagement.Infrastructure.Query.Contracts.Venture;
using RiskManagement.Presentation.Facade.Contracts.Venture;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureController(IVentureCommandFacade commandFacade, IVentureQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
