using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAnalysis;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysis;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysis;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskAnalysisController(IRiskAnalysisCommandFacade commandFacade, IRiskAnalysisQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskAnalysisWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskAnalysisDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskAnalysisWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskAnalysisDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskAnalysisDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskAnalysisRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskAnalysisListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskAnalysisRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskAnalysisDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskAnalysisRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskAnalysisComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
