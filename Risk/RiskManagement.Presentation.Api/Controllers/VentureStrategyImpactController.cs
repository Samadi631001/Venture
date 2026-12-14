using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureStrategyImpact;
using RiskManagement.Infrastructure.Query.Contracts.VentureStrategyImpact;
using RiskManagement.Presentation.Facade.Contracts.VentureStrategyImpact;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VentureStrategyImpactController(IVentureStrategyImpactCommandFacade commandFacade, IVentureStrategyImpactQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VentureStrategyImpactWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVentureStrategyImpactDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VentureStrategyImpactWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVentureStrategyImpactDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VentureStrategyImpactDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VentureStrategyImpactListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VentureStrategyImpactDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VentureStrategyImpactRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VentureStrategyImpactComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
