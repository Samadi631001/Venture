using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalActivity;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalActivity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalActivityController(IEnvironmentalActivityCommandFacade commandFacade, IEnvironmentalActivityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalActivityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalActivityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalActivityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalActivityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalActivityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalActivityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalActivityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalActivityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalActivityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
