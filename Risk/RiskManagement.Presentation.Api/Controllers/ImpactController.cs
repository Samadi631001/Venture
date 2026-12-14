using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Impact;
using RiskManagement.Infrastructure.Query.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ImpactController(IImpactCommandFacade commandFacade, IImpactQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ImpactWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateImpactDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ImpactWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditImpactDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ImpactDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ImpactRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ImpactListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ImpactRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ImpactDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ImpactRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ImpactComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
