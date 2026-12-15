using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibility;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibility;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibility;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureResponsibilityController(IVentureResponsibilityCommandFacade commandFacade, IVentureResponsibilityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureResponsibilityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureResponsibilityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureResponsibilityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureResponsibilityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureResponsibilityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureResponsibilityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureResponsibilityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureResponsibilityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureResponsibilityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
