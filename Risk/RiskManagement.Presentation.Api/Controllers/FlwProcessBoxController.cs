using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.FlwProcessBox;
using RiskManagement.Infrastructure.Query.Contracts.FlwProcessBox;
using RiskManagement.Presentation.Facade.Contracts.FlwProcessBox;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class FlwProcessBoxController(IFlwProcessBoxCommandFacade commandFacade, IFlwProcessBoxQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.FlwProcessBoxWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateFlwProcessBoxDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.FlwProcessBoxWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditFlwProcessBoxDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.FlwProcessBoxDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.FlwProcessBoxRead)]
    [HttpGet("GetList")]
    public Task<Result<List<FlwProcessBoxListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.FlwProcessBoxRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<FlwProcessBoxDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.FlwProcessBoxRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<FlwProcessBoxComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
