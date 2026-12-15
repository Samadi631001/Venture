using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskRecord;
using RiskManagement.Infrastructure.Query.Contracts.RiskRecord;
using RiskManagement.Presentation.Facade.Contracts.RiskRecord;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskRecordController(IRiskRecordCommandFacade commandFacade, IRiskRecordQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskRecordWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskRecordDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskRecordWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskRecordDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskRecordDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskRecordRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskRecordListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskRecordRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskRecordDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskRecordRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskRecordComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
