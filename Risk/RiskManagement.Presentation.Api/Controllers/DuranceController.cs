using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Durance;
using RiskManagement.Infrastructure.Query.Contracts.Durance;
using RiskManagement.Presentation.Facade.Contracts.Durance;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DuranceController(IDuranceCommandFacade commandFacade, IDuranceQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.DuranceWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateDuranceDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.DuranceWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditDuranceDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.DuranceDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.DuranceRead)]
    [HttpGet("GetList")]
    public Task<Result<List<DuranceListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.DuranceRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<DuranceDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.DuranceRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<DuranceComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
