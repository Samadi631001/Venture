using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessStep;
using RiskManagement.Infrastructure.Query.Contracts.ProcessStep;
using RiskManagement.Presentation.Facade.Contracts.ProcessStep;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcessStepController(IProcessStepCommandFacade commandFacade, IProcessStepQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ProcessStepWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateProcessStepDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ProcessStepWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditProcessStepDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ProcessStepDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ProcessStepRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ProcessStepListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ProcessStepRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ProcessStepDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ProcessStepRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ProcessStepComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
