using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Approach;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
using RiskManagement.Presentation.Facade.Contracts.Approach;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApproachController(IApproachCommandFacade commandFacade, IApproachQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ApproachWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateApproachDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ApproachWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditApproachDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ApproachDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ApproachRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ApproachListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ApproachRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ApproachDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ApproachRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ApproachComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
