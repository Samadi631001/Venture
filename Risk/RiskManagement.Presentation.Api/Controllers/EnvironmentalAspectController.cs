using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalAspectController(IEnvironmentalAspectCommandFacade commandFacade, IEnvironmentalAspectQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalAspectWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalAspectDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalAspectWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalAspectDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalAspectDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalAspectRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalAspectListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalAspectRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalAspectDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalAspectRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalAspectComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
