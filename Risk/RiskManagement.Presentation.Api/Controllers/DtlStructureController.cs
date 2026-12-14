using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.DtlStructure;
using RiskManagement.Infrastructure.Query.Contracts.DtlStructure;
using RiskManagement.Presentation.Facade.Contracts.DtlStructure;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;
namespace RiskManagement.Presentation.Api.Controllers;
[Route("api/[controller]")]
[ApiController]
public class DtlStructureController(IDtlStructureCommandFacade commandFacade, IDtlStructureQueryFacade queryFacade) : ControllerBase
{
    [RequirePermission(Permissions.DtlStructureWrite)]
    [HttpPost("Create")]
    public Task<Result<Guid>> Create(CreateDtlStructureDto command) =>
        commandFacade.Create(command);

    [RequirePermission(Permissions.DtlStructureWrite)]
    [HttpPost("Edit")]
    public Task<Result<bool>> Edit(EditDtlStructureDto command) =>
        commandFacade.Edit(command);

    [RequirePermission(Permissions.DtlStructureDelete)]
    [HttpPost("Delete/{guid:guid}")]
    public Task<Result<bool>> Delete(Guid guid, long revision) =>
        commandFacade.Delete(guid, revision);

    [RequirePermission(Permissions.DtlStructureRead)]
    [HttpGet("GetList")]
    public Task<Result<List<DtlStructureListDto>>> List() =>
        queryFacade.List();

    [RequirePermission(Permissions.DtlStructureRead)]
    [HttpGet("GetForEdit/{guid:guid}")]
    public Task<Result<DtlStructureDetailDto>> GetDetails(Guid guid) =>
        queryFacade.GetDetails(guid);

    [RequirePermission(Permissions.DtlStructureRead)]
    [HttpGet("GetForCombo")]
    public Task<Result<List<DtlStructureComboDto>>> GetForCombo() =>
        queryFacade.GetForCombo();

}
