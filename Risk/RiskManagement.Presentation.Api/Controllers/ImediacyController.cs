using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Imediacy;
using RiskManagement.Infrastructure.Query.Contracts.Imediacy;
using RiskManagement.Presentation.Facade.Contracts.Imediacy;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ImediacyController(IImediacyCommandFacade commandFacade, IImediacyQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ImediacyWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateImediacyDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ImediacyWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditImediacyDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ImediacyDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ImediacyRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ImediacyListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ImediacyRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ImediacyDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ImediacyRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ImediacyComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
