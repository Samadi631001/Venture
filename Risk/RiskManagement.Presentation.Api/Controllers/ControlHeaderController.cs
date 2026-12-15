using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlHeader;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
using RiskManagement.Presentation.Facade.Contracts.ControlHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlHeaderController(IControlHeaderCommandFacade commandFacade, IControlHeaderQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ControlHeaderWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateControlHeaderDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ControlHeaderWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditControlHeaderDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ControlHeaderDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ControlHeaderRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ControlHeaderListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ControlHeaderRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ControlHeaderDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ControlHeaderRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ControlHeaderComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
