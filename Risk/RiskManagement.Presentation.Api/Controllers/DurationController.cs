using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Duration;
using RiskManagement.Infrastructure.Query.Contracts.Duration;
using RiskManagement.Presentation.Facade.Contracts.Duration;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DurationController(IDurationCommandFacade commandFacade, IDurationQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.DurationWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateDurationDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.DurationWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditDurationDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.DurationDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.DurationRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<DurationListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.DurationRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<DurationDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.DurationRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<DurationComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
