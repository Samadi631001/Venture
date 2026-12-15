using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskConversion;
using RiskManagement.Infrastructure.Query.Contracts.RiskConversion;
using RiskManagement.Presentation.Facade.Contracts.RiskConversion;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskConversionController(IRiskConversionCommandFacade commandFacade, IRiskConversionQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskConversionWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskConversionDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskConversionWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskConversionDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskConversionDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskConversionRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskConversionListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskConversionRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskConversionDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskConversionRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskConversionComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
