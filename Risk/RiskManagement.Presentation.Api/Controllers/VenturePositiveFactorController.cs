using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositiveFactor;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;
using RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class VenturePositiveFactorController(IVenturePositiveFactorCommandFacade commandFacade, IVenturePositiveFactorQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.VenturePositiveFactorWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateVenturePositiveFactorDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.VenturePositiveFactorWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditVenturePositiveFactorDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.VenturePositiveFactorDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    [HttpGet("GetList")]
    public Task<Result<List<VenturePositiveFactorListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<VenturePositiveFactorDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.VenturePositiveFactorRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<VenturePositiveFactorComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
