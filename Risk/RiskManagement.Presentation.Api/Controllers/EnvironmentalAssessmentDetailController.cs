using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAssessmentDetail;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAssessmentDetail;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalAssessmentDetailController(IEnvironmentalAssessmentDetailCommandFacade commandFacade, IEnvironmentalAssessmentDetailQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalAssessmentDetailDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalAssessmentDetailDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalAssessmentDetailListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalAssessmentDetailDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalAssessmentDetailRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalAssessmentDetailComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
