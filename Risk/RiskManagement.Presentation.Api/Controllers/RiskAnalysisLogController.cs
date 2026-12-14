using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Infrastructure.Query.Contracts.RiskAnalysisLog;
using RiskManagement.Presentation.Facade.Contracts.RiskAnalysisLog;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskAnalysisLogController(IRiskAnalysisLogQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskAnalysisLogListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskAnalysisLogDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskAnalysisLogRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskAnalysisLogComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
