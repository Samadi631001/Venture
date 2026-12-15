using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationManagementComment;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;
using RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdentificationManagementCommentController(IIdentificationManagementCommentCommandFacade commandFacade, IIdentificationManagementCommentQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateIdentificationManagementCommentDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditIdentificationManagementCommentDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.IdentificationManagementCommentDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.IdentificationManagementCommentRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<IdentificationManagementCommentListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.IdentificationManagementCommentRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<IdentificationManagementCommentDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.IdentificationManagementCommentRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<IdentificationManagementCommentComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
