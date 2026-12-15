using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationControlComment;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;
using RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdentificationControlCommentController(IIdentificationControlCommentCommandFacade commandFacade, IIdentificationControlCommentQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.IdentificationControlCommentWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateIdentificationControlCommentDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.IdentificationControlCommentWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditIdentificationControlCommentDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.IdentificationControlCommentDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.IdentificationControlCommentRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<IdentificationControlCommentListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.IdentificationControlCommentRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<IdentificationControlCommentDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.IdentificationControlCommentRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<IdentificationControlCommentComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
