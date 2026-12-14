using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Complexity;
using RiskManagement.Infrastructure.Query.Contracts.Complexity;
using RiskManagement.Presentation.Facade.Contracts.Complexity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class ComplexityController(IComplexityCommandFacade commandFacade, IComplexityQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.ComplexityWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateComplexityDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.ComplexityWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditComplexityDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.ComplexityDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.ComplexityRead)]
    [HttpGet("GetList")]
    public Task<Result<List<ComplexityListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.ComplexityRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<ComplexityDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.ComplexityRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<ComplexityComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
