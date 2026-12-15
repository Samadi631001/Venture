using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessment;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalAssessmentController(IEnvironmentalAssessmentCommandFacade commandFacade, IEnvironmentalAssessmentQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalAssessmentDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalAssessmentDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalAssessmentDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalAssessmentListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalAssessmentDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalAssessmentComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
