using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlDetail;
using RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
using RiskManagement.Presentation.Facade.Contracts.ControlDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ControlDetailController(IControlDetailCommandFacade commandFacade, IControlDetailQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ControlDetailWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateControlDetailDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ControlDetailWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditControlDetailDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ControlDetailDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ControlDetailRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ControlDetailListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ControlDetailRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ControlDetailDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ControlDetailRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ControlDetailComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
