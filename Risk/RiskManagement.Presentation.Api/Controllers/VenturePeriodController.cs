using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePeriod;
using RiskManagement.Infrastructure.Query.Contracts.VenturePeriod;
using RiskManagement.Presentation.Facade.Contracts.VenturePeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenturePeriodController(IVenturePeriodCommandFacade commandFacade, IVenturePeriodQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VenturePeriodWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVenturePeriodDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VenturePeriodWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVenturePeriodDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VenturePeriodDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VenturePeriodRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VenturePeriodListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VenturePeriodRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VenturePeriodDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VenturePeriodRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VenturePeriodComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
