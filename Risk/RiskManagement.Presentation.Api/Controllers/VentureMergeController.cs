using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureMerge;
using RiskManagement.Infrastructure.Query.Contracts.VentureMerge;
using RiskManagement.Presentation.Facade.Contracts.VentureMerge;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureMergeController(IVentureMergeCommandFacade commandFacade, IVentureMergeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureMergeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureMergeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureMergeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureMergeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureMergeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureMergeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureMergeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureMergeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureMergeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureMergeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureMergeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
