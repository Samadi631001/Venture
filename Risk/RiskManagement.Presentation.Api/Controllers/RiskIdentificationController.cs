using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskIdentification;
using RiskManagement.Infrastructure.Query.Contracts.RiskIdentification;
using RiskManagement.Presentation.Facade.Contracts.RiskIdentification;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskIdentificationController(IRiskIdentificationCommandFacade commandFacade, IRiskIdentificationQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskIdentificationWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskIdentificationDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskIdentificationWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskIdentificationDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskIdentificationDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskIdentificationRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskIdentificationListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskIdentificationRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskIdentificationDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskIdentificationRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskIdentificationComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
