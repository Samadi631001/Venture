using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Compatibility;
using RiskManagement.Infrastructure.Query.Contracts.Compatibility;
using RiskManagement.Presentation.Facade.Contracts.Compatibility;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompatibilityController(ICompatibilityCommandFacade commandFacade, ICompatibilityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.CompatibilityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateCompatibilityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.CompatibilityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditCompatibilityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.CompatibilityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.CompatibilityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<CompatibilityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.CompatibilityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<CompatibilityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.CompatibilityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<CompatibilityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
