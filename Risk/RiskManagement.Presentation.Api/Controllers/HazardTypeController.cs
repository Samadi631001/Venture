using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.HazardType;
using RiskManagement.Infrastructure.Query.Contracts.HazardType;
using RiskManagement.Presentation.Facade.Contracts.HazardType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class HazardTypeController(IHazardTypeCommandFacade commandFacade, IHazardTypeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.HazardTypeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateHazardTypeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.HazardTypeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditHazardTypeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.HazardTypeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.HazardTypeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<HazardTypeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.HazardTypeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<HazardTypeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.HazardTypeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<HazardTypeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
