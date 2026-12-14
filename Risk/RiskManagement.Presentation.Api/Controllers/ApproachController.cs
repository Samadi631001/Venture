using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Approach;
using RiskManagement.Infrastructure.Query.Contracts.Approach;
using RiskManagement.Presentation.Facade.Contracts.Approach;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ApproachController(IApproachCommandFacade commandFacade, IApproachQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ApproachWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateApproachDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ApproachWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditApproachDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ApproachDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ApproachRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ApproachListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ApproachRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ApproachDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ApproachRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ApproachComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
