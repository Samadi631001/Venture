using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskForm;
using RiskManagement.Infrastructure.Query.Contracts.RiskForm;
using RiskManagement.Presentation.Facade.Contracts.RiskForm;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskFormController(IRiskFormCommandFacade commandFacade, IRiskFormQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskFormWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskFormDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskFormWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskFormDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskFormDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskFormRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskFormListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskFormRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskFormDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskFormRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskFormComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
