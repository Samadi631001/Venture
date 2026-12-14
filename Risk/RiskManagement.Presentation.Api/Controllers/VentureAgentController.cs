using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureAgent;
using RiskManagement.Infrastructure.Query.Contracts.VentureAgent;
using RiskManagement.Presentation.Facade.Contracts.VentureAgent;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureAgentController(IVentureAgentCommandFacade commandFacade, IVentureAgentQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureAgentWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureAgentDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureAgentWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureAgentDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureAgentDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureAgentRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureAgentListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureAgentRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureAgentDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureAgentRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureAgentComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
