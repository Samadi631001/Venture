using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.InternalRiskType;
using RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;
using RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class InternalRiskTypeController(IInternalRiskTypeCommandFacade commandFacade, IInternalRiskTypeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.InternalRiskTypeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateInternalRiskTypeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.InternalRiskTypeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditInternalRiskTypeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.InternalRiskTypeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.InternalRiskTypeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<InternalRiskTypeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.InternalRiskTypeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<InternalRiskTypeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.InternalRiskTypeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<InternalRiskTypeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
