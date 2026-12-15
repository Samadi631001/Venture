using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureProbability;
using RiskManagement.Infrastructure.Query.Contracts.VentureProbability;
using RiskManagement.Presentation.Facade.Contracts.VentureProbability;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureProbabilityController(IVentureProbabilityCommandFacade commandFacade, IVentureProbabilityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureProbabilityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureProbabilityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureProbabilityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureProbabilityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureProbabilityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureProbabilityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureProbabilityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureProbabilityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureProbabilityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureProbabilityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureProbabilityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
