using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.JobHazardAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.JobHazardAnalysis;
using RiskManagement.Presentation.Facade.Contracts.JobHazardAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobHazardAnalysisController(IJobHazardAnalysisCommandFacade commandFacade, IJobHazardAnalysisQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.JobHazardAnalysisWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateJobHazardAnalysisDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.JobHazardAnalysisWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditJobHazardAnalysisDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.JobHazardAnalysisDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.JobHazardAnalysisRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<JobHazardAnalysisListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.JobHazardAnalysisRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<JobHazardAnalysisDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.JobHazardAnalysisRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<JobHazardAnalysisComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
