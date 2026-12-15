using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.FormDefinition;
using RiskManagement.Infrastructure.Query.Contracts.FormDefinition;
using RiskManagement.Presentation.Facade.Contracts.FormDefinition;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FormDefinitionController(IFormDefinitionCommandFacade commandFacade, IFormDefinitionQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.FormDefinitionWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateFormDefinitionDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.FormDefinitionWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditFormDefinitionDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.FormDefinitionDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.FormDefinitionRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<FormDefinitionListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.FormDefinitionRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<FormDefinitionDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.FormDefinitionRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<FormDefinitionComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
