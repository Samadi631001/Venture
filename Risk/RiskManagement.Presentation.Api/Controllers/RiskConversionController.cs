using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskConversion;
using RiskManagement.Infrastructure.Query.Contracts.RiskConversion;
using RiskManagement.Presentation.Facade.Contracts.RiskConversion;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class RiskConversionController(IRiskConversionCommandFacade commandFacade, IRiskConversionQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.RiskConversionWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateRiskConversionDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.RiskConversionWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditRiskConversionDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.RiskConversionDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.RiskConversionRead)]
    [HttpGet("GetList")]
    public Task<Result<List<RiskConversionListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.RiskConversionRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<RiskConversionDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.RiskConversionRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<RiskConversionComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
