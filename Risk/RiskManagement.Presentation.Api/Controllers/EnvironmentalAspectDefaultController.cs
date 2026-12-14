using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalAspectDefault;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalAspectDefaultController(IEnvironmentalAspectDefaultCommandFacade commandFacade, IEnvironmentalAspectDefaultQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalAspectDefaultDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalAspectDefaultDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalAspectDefaultListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalAspectDefaultDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalAspectDefaultRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalAspectDefaultComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
