using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.FormDefinition;
using RiskManagement.Infrastructure.Query.Contracts.FormDefinition;
using RiskManagement.Presentation.Facade.Contracts.FormDefinition;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class FormDefinitionController(IFormDefinitionCommandFacade commandFacade, IFormDefinitionQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.FormDefinitionWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateFormDefinitionDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.FormDefinitionWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditFormDefinitionDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.FormDefinitionDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.FormDefinitionRead)]
    [HttpGet("GetList")]
    public Task<Result<List<FormDefinitionListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.FormDefinitionRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<FormDefinitionDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.FormDefinitionRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<FormDefinitionComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
