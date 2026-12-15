using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;
using RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureAnalysisController(IVentureAnalysisCommandFacade commandFacade, IVentureAnalysisQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureAnalysisWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureAnalysisDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureAnalysisWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureAnalysisDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureAnalysisDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureAnalysisRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureAnalysisListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureAnalysisRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureAnalysisDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureAnalysisRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureAnalysisComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
