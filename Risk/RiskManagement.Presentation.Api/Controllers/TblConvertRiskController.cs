using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.TblConvertRisk;
using RiskManagement.Infrastructure.Query.Contracts.TblConvertRisk;
using RiskManagement.Presentation.Facade.Contracts.TblConvertRisk;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class TblConvertRiskController(ITblConvertRiskCommandFacade commandFacade, ITblConvertRiskQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.TblConvertRiskWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateTblConvertRiskDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.TblConvertRiskWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditTblConvertRiskDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.TblConvertRiskDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.TblConvertRiskRead)]
    [HttpGet("GetList")]
    public Task<Result<List<TblConvertRiskListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.TblConvertRiskRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<TblConvertRiskDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.TblConvertRiskRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<TblConvertRiskComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
