using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalTemplateUnit;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalTemplateUnitController(IEnvironmentalTemplateUnitCommandFacade commandFacade, IEnvironmentalTemplateUnitQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalTemplateUnitDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalTemplateUnitDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalTemplateUnitListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalTemplateUnitDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalTemplateUnitRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalTemplateUnitComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
