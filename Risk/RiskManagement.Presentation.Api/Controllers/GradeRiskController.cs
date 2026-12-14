using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.GradeRisk;
using RiskManagement.Infrastructure.Query.Contracts.GradeRisk;
using RiskManagement.Presentation.Facade.Contracts.GradeRisk;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class GradeRiskController(IGradeRiskCommandFacade commandFacade, IGradeRiskQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.GradeRiskWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateGradeRiskDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.GradeRiskWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditGradeRiskDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.GradeRiskDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.GradeRiskRead)]
    [HttpGet("GetList")]
    public Task<Result<List<GradeRiskListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.GradeRiskRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<GradeRiskDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.GradeRiskRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<GradeRiskComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

    [RequirePermission(Permissions.GradeRiskRead)]
    [HttpGet("GetMatrix")]
    public Task<Result<List<GradeRiskMatrixDto>>> GetMatrix() =>
        queryFacade.GetMatrix();
}
