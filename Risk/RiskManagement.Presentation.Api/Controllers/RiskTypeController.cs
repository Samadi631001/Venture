using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskType;
using RiskManagement.Infrastructure.Query.Contracts.RiskType;
using RiskManagement.Presentation.Facade.Contracts.RiskType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskTypeController(IRiskTypeCommandFacade commandFacade, IRiskTypeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskTypeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskTypeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskTypeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskTypeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskTypeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskTypeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskTypeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskTypeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskTypeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskTypeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskTypeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
