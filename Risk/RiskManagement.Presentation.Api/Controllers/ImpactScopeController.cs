using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImpactScope;
using RiskManagement.Infrastructure.Query.Contracts.ImpactScope;
using RiskManagement.Presentation.Facade.Contracts.ImpactScope;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ImpactScopeController(IImpactScopeCommandFacade commandFacade, IImpactScopeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ImpactScopeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateImpactScopeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ImpactScopeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditImpactScopeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ImpactScopeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ImpactScopeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ImpactScopeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ImpactScopeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ImpactScopeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ImpactScopeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ImpactScopeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
