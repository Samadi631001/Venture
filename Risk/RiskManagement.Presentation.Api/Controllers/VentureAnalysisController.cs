using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.VentureAnalysis;
using RiskManagement.Presentation.Facade.Contracts.VentureAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureAnalysisController(IVentureAnalysisCommandFacade commandFacade, IVentureAnalysisQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureAnalysisWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureAnalysisDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureAnalysisWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureAnalysisDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureAnalysisDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureAnalysisRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureAnalysisListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureAnalysisRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureAnalysisRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureAnalysisComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
