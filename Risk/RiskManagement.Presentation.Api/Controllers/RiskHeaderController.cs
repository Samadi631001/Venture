using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskHeader;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
using RiskManagement.Presentation.Facade.Contracts.RiskHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskHeaderController(IRiskHeaderCommandFacade commandFacade, IRiskHeaderQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskHeaderWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskHeaderDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskHeaderWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskHeaderDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskHeaderDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskHeaderRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskHeaderListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskHeaderRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskHeaderDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskHeaderRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskHeaderComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
