using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Consequence;
using RiskManagement.Infrastructure.Query.Contracts.Consequence;
using RiskManagement.Presentation.Facade.Contracts.Consequence;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ConsequenceController(IConsequenceCommandFacade commandFacade, IConsequenceQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ConsequenceWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateConsequenceDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ConsequenceWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditConsequenceDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ConsequenceDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ConsequenceRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ConsequenceListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ConsequenceRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ConsequenceDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ConsequenceRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ConsequenceComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
