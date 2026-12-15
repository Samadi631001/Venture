using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazard;
using RiskManagement.Infrastructure.Query.Contracts.JobHazard;
using RiskManagement.Presentation.Facade.Contracts.JobHazard;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobHazardController(IJobHazardCommandFacade commandFacade, IJobHazardQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.JobHazardWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateJobHazardDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.JobHazardWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditJobHazardDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.JobHazardDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.JobHazardRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<JobHazardListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.JobHazardRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<JobHazardDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.JobHazardRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<JobHazardComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
