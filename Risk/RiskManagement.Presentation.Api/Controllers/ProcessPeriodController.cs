using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessPeriod;
using RiskManagement.Infrastructure.Query.Contracts.ProcessPeriod;
using RiskManagement.Presentation.Facade.Contracts.ProcessPeriod;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProcessPeriodController(IProcessPeriodCommandFacade commandFacade, IProcessPeriodQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ProcessPeriodWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateProcessPeriodDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ProcessPeriodWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditProcessPeriodDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ProcessPeriodDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ProcessPeriodRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ProcessPeriodListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ProcessPeriodRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ProcessPeriodDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ProcessPeriodRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ProcessPeriodComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
