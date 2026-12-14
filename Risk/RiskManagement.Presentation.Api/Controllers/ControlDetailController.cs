using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlDetail;
using RiskManagement.Infrastructure.Query.Contracts.ControlDetail;
using RiskManagement.Presentation.Facade.Contracts.ControlDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ControlDetailController(IControlDetailCommandFacade commandFacade, IControlDetailQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ControlDetailWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateControlDetailDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ControlDetailWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditControlDetailDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ControlDetailDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ControlDetailRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ControlDetailListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ControlDetailRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ControlDetailDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ControlDetailRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ControlDetailComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
