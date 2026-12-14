using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskRecord;
using RiskManagement.Infrastructure.Query.Contracts.RiskRecord;
using RiskManagement.Presentation.Facade.Contracts.RiskRecord;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskRecordController(IRiskRecordCommandFacade commandFacade, IRiskRecordQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskRecordWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskRecordDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskRecordWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskRecordDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskRecordDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskRecordRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskRecordListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskRecordRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskRecordDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskRecordRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskRecordComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
