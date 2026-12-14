using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.AffectDomain;
using RiskManagement.Infrastructure.Query.Contracts.AffectDomain;
using RiskManagement.Presentation.Facade.Contracts.AffectDomain;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class AffectDomainController(IAffectDomainCommandFacade commandFacade, IAffectDomainQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.AffectDomainWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateAffectDomainDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.AffectDomainWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditAffectDomainDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.AffectDomainDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.AffectDomainRead)]
    [HttpGet("GetList")]
    public Task<Result<List<AffectDomainListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.AffectDomainRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<AffectDomainDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.AffectDomainRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<AffectDomainComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
