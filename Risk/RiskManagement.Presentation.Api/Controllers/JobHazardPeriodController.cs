using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardPeriod;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardPeriod;
using RiskManagement.Presentation.Facade.Contracts.JobHazardPeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobHazardPeriodController(IJobHazardPeriodCommandFacade commandFacade, IJobHazardPeriodQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.JobHazardPeriodWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateJobHazardPeriodDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.JobHazardPeriodWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditJobHazardPeriodDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.JobHazardPeriodDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.JobHazardPeriodRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<JobHazardPeriodListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.JobHazardPeriodRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<JobHazardPeriodDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.JobHazardPeriodRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<JobHazardPeriodComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
