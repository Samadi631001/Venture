using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessPeriod;
using RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;
using RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProcessPeriodController(IProcessPeriodCommandFacade commandFacade, IProcessPeriodQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ProcessPeriodWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateProcessPeriodDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ProcessPeriodWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditProcessPeriodDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ProcessPeriodDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ProcessPeriodRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ProcessPeriodListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ProcessPeriodRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ProcessPeriodDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ProcessPeriodRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ProcessPeriodComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
