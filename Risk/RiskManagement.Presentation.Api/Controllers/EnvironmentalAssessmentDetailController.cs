using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalAssessmentDetailController(IEnvironmentalAssessmentDetailCommandFacade commandFacade, IEnvironmentalAssessmentDetailQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalAssessmentDetailDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalAssessmentDetailDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalAssessmentDetailDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalAssessmentDetailListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalAssessmentDetailDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalAssessmentDetailComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
