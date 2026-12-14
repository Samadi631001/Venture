using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.StraImpactItem;
using RiskManagement.Infrastructure.Query.Contracts.StraImpactItem;
using RiskManagement.Presentation.Facade.Contracts.StraImpactItem;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class StraImpactItemController(IStraImpactItemCommandFacade commandFacade, IStraImpactItemQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.StraImpactItemWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateStraImpactItemDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.StraImpactItemWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditStraImpactItemDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.StraImpactItemDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.StraImpactItemRead)]
    [HttpGet("GetList")]
    public Task<Result<List<StraImpactItemListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.StraImpactItemRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<StraImpactItemDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.StraImpactItemRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<StraImpactItemComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
