using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportField;
using RiskManagement.Infrastructure.Query.Contracts.ImportField;
using RiskManagement.Presentation.Facade.Contracts.ImportField;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ImportFieldController(IImportFieldCommandFacade commandFacade, IImportFieldQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ImportFieldWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateImportFieldDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ImportFieldWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditImportFieldDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ImportFieldDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ImportFieldRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ImportFieldListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ImportFieldRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ImportFieldDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ImportFieldRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ImportFieldComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
