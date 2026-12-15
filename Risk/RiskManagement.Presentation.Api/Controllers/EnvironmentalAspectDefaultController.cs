using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalAspectDefaultController(IEnvironmentalAspectDefaultCommandFacade commandFacade, IEnvironmentalAspectDefaultQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalAspectDefaultDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalAspectDefaultDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalAspectDefaultDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalAspectDefaultListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalAspectDefaultDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalAspectDefaultComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
