using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskIdentification;
using RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;
using RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskIdentificationController(IRiskIdentificationCommandFacade commandFacade, IRiskIdentificationQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskIdentificationWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskIdentificationDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskIdentificationWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskIdentificationDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskIdentificationDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskIdentificationRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskIdentificationListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskIdentificationRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskIdentificationDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskIdentificationRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskIdentificationComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
