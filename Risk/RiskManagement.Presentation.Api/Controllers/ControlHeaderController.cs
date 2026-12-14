using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ControlHeader;
using RiskManagement.Infrastructure.Query.Contracts.ControlHeader;
using RiskManagement.Presentation.Facade.Contracts.ControlHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ControlHeaderController(IControlHeaderCommandFacade commandFacade, IControlHeaderQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ControlHeaderWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateControlHeaderDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ControlHeaderWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditControlHeaderDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ControlHeaderDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ControlHeaderRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ControlHeaderListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ControlHeaderRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ControlHeaderDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ControlHeaderRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ControlHeaderComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
