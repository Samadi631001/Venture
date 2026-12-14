using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalMeasurement;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class EnvironmentalMeasurementController(IEnvironmentalMeasurementCommandFacade commandFacade, IEnvironmentalMeasurementQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateEnvironmentalMeasurementDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditEnvironmentalMeasurementDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.EnvironmentalMeasurementDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    [HttpGet("GetList")]
    public Task<Result<List<EnvironmentalMeasurementListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<EnvironmentalMeasurementDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<EnvironmentalMeasurementComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
