using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Intensity;
using RiskManagement.Infrastructure.Query.Contracts.Intensity;
using RiskManagement.Presentation.Facade.Contracts.Intensity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class IntensityController(IIntensityCommandFacade commandFacade, IIntensityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.IntensityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateIntensityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.IntensityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditIntensityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.IntensityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.IntensityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<IntensityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.IntensityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<IntensityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.IntensityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<IntensityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
