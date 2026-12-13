using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Probability;
using RiskManagement.Infrastructure.Query.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ProbabilityController(IProbabilityCommandFacade commandFacade, IProbabilityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ProbabilityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateProbabilityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ProbabilityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditProbabilityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ProbabilityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ProbabilityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ProbabilityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ProbabilityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ProbabilityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ProbabilityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ProbabilityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
