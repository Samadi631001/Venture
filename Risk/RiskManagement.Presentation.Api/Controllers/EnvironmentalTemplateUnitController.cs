using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalTemplateUnitController(IEnvironmentalTemplateUnitCommandFacade commandFacade, IEnvironmentalTemplateUnitQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalTemplateUnitDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalTemplateUnitDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalTemplateUnitDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalTemplateUnitListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalTemplateUnitDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalTemplateUnitComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
