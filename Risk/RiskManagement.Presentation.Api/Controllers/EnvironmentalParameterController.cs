using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalParameter;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalParameterController(IEnvironmentalParameterCommandFacade commandFacade, IEnvironmentalParameterQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalParameterWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalParameterDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalParameterWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalParameterDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalParameterDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalParameterRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalParameterListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalParameterRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalParameterDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalParameterRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalParameterComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
