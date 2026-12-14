using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ProcessDorehHdr;
using RiskManagement.Infrastructure.Query.Contracts.ProcessDorehHdr;
using RiskManagement.Presentation.Facade.Contracts.ProcessDorehHdr;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProcessDorehHdrController(IProcessDorehHdrCommandFacade commandFacade, IProcessDorehHdrQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ProcessDorehHdrWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateProcessDorehHdrDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ProcessDorehHdrWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditProcessDorehHdrDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ProcessDorehHdrDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ProcessDorehHdrListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ProcessDorehHdrDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ProcessDorehHdrRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ProcessDorehHdrComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
