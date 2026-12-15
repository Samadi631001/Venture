using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardFactor;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardFactor;
using RiskManagement.Presentation.Facade.Contracts.JobHazardFactor;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobHazardFactorController(IJobHazardFactorCommandFacade commandFacade, IJobHazardFactorQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.JobHazardFactorWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateJobHazardFactorDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.JobHazardFactorWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditJobHazardFactorDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.JobHazardFactorDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.JobHazardFactorRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<JobHazardFactorListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.JobHazardFactorRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<JobHazardFactorDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.JobHazardFactorRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<JobHazardFactorComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
