using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportLayout;
using RiskManagement.Infrastructure.Query.Contracts.ImportLayout;
using RiskManagement.Presentation.Facade.Contracts.ImportLayout;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ImportLayoutController(IImportLayoutCommandFacade commandFacade, IImportLayoutQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ImportLayoutWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateImportLayoutDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ImportLayoutWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditImportLayoutDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ImportLayoutDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ImportLayoutRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ImportLayoutListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ImportLayoutRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ImportLayoutDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ImportLayoutRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ImportLayoutComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
