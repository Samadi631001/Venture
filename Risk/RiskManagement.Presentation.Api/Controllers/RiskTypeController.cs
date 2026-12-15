using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskType;
using RiskManagement.Infrastructure.Query.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskTypeController(IRiskTypeCommandFacade commandFacade, IRiskTypeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskTypeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskTypeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskTypeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskTypeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskTypeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskTypeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskTypeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskTypeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskTypeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskTypeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskTypeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
