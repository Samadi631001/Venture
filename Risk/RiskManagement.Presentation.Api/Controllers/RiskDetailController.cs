using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskDetail;
using RiskManagement.Infrastructure.Query.Contracts.RiskDetail;
using RiskManagement.Presentation.Facade.Contracts.RiskDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskDetailController(IRiskDetailCommandFacade commandFacade, IRiskDetailQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskDetailWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskDetailDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskDetailWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskDetailDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskDetailDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskDetailRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskDetailListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskDetailRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskDetailDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskDetailRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskDetailComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
