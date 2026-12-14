using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationManagementComment;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationManagementComment;
using RiskManagement.Presentation.Facade.Contracts.IdentificationManagementComment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IdentificationManagementCommentController(IIdentificationManagementCommentCommandFacade commandFacade, IIdentificationManagementCommentQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIdentificationManagementCommentDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IdentificationManagementCommentWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIdentificationManagementCommentDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IdentificationManagementCommentDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IdentificationManagementCommentListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IdentificationManagementCommentDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IdentificationManagementCommentRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IdentificationManagementCommentComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
