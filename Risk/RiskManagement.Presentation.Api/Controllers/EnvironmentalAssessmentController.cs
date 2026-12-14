using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessment;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessment;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessment;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalAssessmentController(IEnvironmentalAssessmentCommandFacade commandFacade, IEnvironmentalAssessmentQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalAssessmentDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalAssessmentListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalAssessmentDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalAssessmentRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalAssessmentComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
