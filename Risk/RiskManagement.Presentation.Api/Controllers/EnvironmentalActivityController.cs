using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalActivityController(IEnvironmentalActivityCommandFacade commandFacade, IEnvironmentalActivityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalActivityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalActivityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalActivityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalActivityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalActivityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalActivityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalActivityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalActivityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalActivityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalActivityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalActivityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
