using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskAnalysisController(IRiskAnalysisCommandFacade commandFacade, IRiskAnalysisQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskAnalysisWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskAnalysisDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskAnalysisWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskAnalysisDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskAnalysisDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskAnalysisRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskAnalysisListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskAnalysisRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskAnalysisDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskAnalysisRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskAnalysisComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
