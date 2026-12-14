using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositive;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositive;
using RiskManagement.Presentation.Facade.Contracts.VenturePositive;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VenturePositiveController(IVenturePositiveCommandFacade commandFacade, IVenturePositiveQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VenturePositiveWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVenturePositiveDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VenturePositiveWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVenturePositiveDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VenturePositiveDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VenturePositiveRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VenturePositiveListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VenturePositiveRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VenturePositiveDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VenturePositiveRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VenturePositiveComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
