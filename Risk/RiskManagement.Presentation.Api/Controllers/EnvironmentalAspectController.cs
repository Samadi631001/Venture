using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspect;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspect;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspect;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalAspectController(IEnvironmentalAspectCommandFacade commandFacade, IEnvironmentalAspectQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalAspectWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalAspectDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalAspectWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalAspectDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalAspectDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalAspectListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalAspectDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalAspectRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalAspectComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
