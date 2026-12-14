using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskGrade;
using RiskManagement.Infrastructure.Query.Contracts.RiskGrade;
using RiskManagement.Presentation.Facade.Contracts.RiskGrade;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskGradeController(IRiskGradeCommandFacade commandFacade, IRiskGradeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskGradeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskGradeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskGradeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskGradeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskGradeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskGradeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskGradeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskGradeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskGradeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskGradeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskGradeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

    [RequirePermission(Permissions.RiskGradeRead)]
    [HttpGet("GetMatrix")]
    public Task<Result<List<RiskGradeMatrixDto>>> GetMatrix() =>
        queryFacade.GetMatrix();
}
