using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Intensity;
using RiskManagement.Infrastructure.Query.Contracts.Intensity;
using RiskManagement.Presentation.Facade.Contracts.Intensity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntensityController(IIntensityCommandFacade commandFacade, IIntensityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.IntensityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateIntensityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.IntensityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditIntensityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.IntensityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.IntensityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<IntensityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.IntensityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<IntensityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.IntensityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<IntensityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
