using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateAspect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalTemplateAspectController(IEnvironmentalTemplateAspectCommandFacade commandFacade, IEnvironmentalTemplateAspectQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalTemplateAspectDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalTemplateAspectWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalTemplateAspectDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalTemplateAspectDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalTemplateAspectListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalTemplateAspectDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalTemplateAspectRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalTemplateAspectComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
