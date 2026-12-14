using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.IdentificationControlComment;
using RiskManagement.Infrastructure.Query.Contracts.IdentificationControlComment;
using RiskManagement.Presentation.Facade.Contracts.IdentificationControlComment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IdentificationControlCommentController(IIdentificationControlCommentCommandFacade commandFacade, IIdentificationControlCommentQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IdentificationControlCommentWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIdentificationControlCommentDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IdentificationControlCommentWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIdentificationControlCommentDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IdentificationControlCommentDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IdentificationControlCommentListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IdentificationControlCommentDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IdentificationControlCommentRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IdentificationControlCommentComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
