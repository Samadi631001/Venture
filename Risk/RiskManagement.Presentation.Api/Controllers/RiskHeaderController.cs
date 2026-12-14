using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskHeader;
using RiskManagement.Infrastructure.Query.Contracts.RiskHeader;
using RiskManagement.Presentation.Facade.Contracts.RiskHeader;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskHeaderController(IRiskHeaderCommandFacade commandFacade, IRiskHeaderQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskHeaderWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskHeaderDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskHeaderWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskHeaderDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskHeaderDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskHeaderRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskHeaderListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskHeaderRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskHeaderDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskHeaderRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskHeaderComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
