using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessStep;
using RiskManagement.Infrastructure.Query.Contracts.ProcessStep;
using RiskManagement.Presentation.Facade.Contracts.ProcessStep;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProcessStepController(IProcessStepCommandFacade commandFacade, IProcessStepQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ProcessStepWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateProcessStepDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ProcessStepWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditProcessStepDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ProcessStepDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ProcessStepRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ProcessStepListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ProcessStepRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ProcessStepDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ProcessStepRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ProcessStepComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
