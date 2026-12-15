using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAssessmentForm;
using RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;
using RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskAssessmentFormController(IRiskAssessmentFormCommandFacade commandFacade, IRiskAssessmentFormQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskAssessmentFormWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskAssessmentFormDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskAssessmentFormWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskAssessmentFormDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskAssessmentFormDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskAssessmentFormRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskAssessmentFormListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskAssessmentFormRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskAssessmentFormDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskAssessmentFormRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskAssessmentFormComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
