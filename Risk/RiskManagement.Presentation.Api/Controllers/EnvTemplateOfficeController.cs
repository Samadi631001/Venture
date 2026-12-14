using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvTemplateOffice;
using RiskManagement.Infrastructure.Query.Contracts.EnvTemplateOffice;
using RiskManagement.Presentation.Facade.Contracts.EnvTemplateOffice;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvTemplateOfficeController(IEnvTemplateOfficeCommandFacade commandFacade, IEnvTemplateOfficeQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvTemplateOfficeWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvTemplateOfficeDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvTemplateOfficeWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvTemplateOfficeDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvTemplateOfficeDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvTemplateOfficeListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvTemplateOfficeDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvTemplateOfficeRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvTemplateOfficeComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
