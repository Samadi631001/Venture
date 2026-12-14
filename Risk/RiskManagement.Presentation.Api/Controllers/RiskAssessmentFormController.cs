using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskAssessmentForm;
using RiskManagement.Infrastructure.Query.Contracts.RiskAssessmentForm;
using RiskManagement.Presentation.Facade.Contracts.RiskAssessmentForm;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskAssessmentFormController(IRiskAssessmentFormCommandFacade commandFacade, IRiskAssessmentFormQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskAssessmentFormWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskAssessmentFormDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskAssessmentFormWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskAssessmentFormDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskAssessmentFormDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskAssessmentFormListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskAssessmentFormDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskAssessmentFormRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskAssessmentFormComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
