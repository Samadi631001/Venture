using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvFeatureDefault;
using RiskManagement.Infrastructure.Query.Contracts.EnvFeatureDefault;
using RiskManagement.Presentation.Facade.Contracts.EnvFeatureDefault;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvFeatureDefaultController(IEnvFeatureDefaultCommandFacade commandFacade, IEnvFeatureDefaultQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvFeatureDefaultWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvFeatureDefaultDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvFeatureDefaultWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvFeatureDefaultDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvFeatureDefaultDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvFeatureDefaultListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvFeatureDefaultDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvFeatureDefaultRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvFeatureDefaultComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
