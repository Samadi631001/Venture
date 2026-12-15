using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalTemplateActivityController(IEnvironmentalTemplateActivityCommandFacade commandFacade, IEnvironmentalTemplateActivityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalTemplateActivityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalTemplateActivityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalTemplateActivityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalTemplateActivityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalTemplateActivityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalTemplateActivityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalTemplateActivityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalTemplateActivityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
