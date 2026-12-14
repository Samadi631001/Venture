using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.HdrStructure;
using RiskManagement.Infrastructure.Query.Contracts.HdrStructure;
using RiskManagement.Presentation.Facade.Contracts.HdrStructure;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class HdrStructureController(IHdrStructureCommandFacade commandFacade, IHdrStructureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.HdrStructureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateHdrStructureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.HdrStructureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditHdrStructureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.HdrStructureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.HdrStructureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<HdrStructureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.HdrStructureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<HdrStructureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.HdrStructureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<HdrStructureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
