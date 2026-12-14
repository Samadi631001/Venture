using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskMain;
using RiskManagement.Infrastructure.Query.Contracts.RiskMain;
using RiskManagement.Presentation.Facade.Contracts.RiskMain;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskMainController(IRiskMainCommandFacade commandFacade, IRiskMainQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskMainWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskMainDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskMainWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskMainDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskMainDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskMainRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskMainListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskMainRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskMainDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskMainRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskMainComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
