using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalParameter;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalParameter;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalParameterController(IEnvironmentalParameterCommandFacade commandFacade, IEnvironmentalParameterQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalParameterWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalParameterDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalParameterWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalParameterDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalParameterDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalParameterListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalParameterDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalParameterRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalParameterComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
