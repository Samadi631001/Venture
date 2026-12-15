using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureResponsibleUnit;
using RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;
using RiskManagement.Presentation.Facade.Contracts.VentureResponsibleUnit;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureResponsibleUnitController(IVentureResponsibleUnitCommandFacade commandFacade, IVentureResponsibleUnitQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureResponsibleUnitDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureResponsibleUnitWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureResponsibleUnitDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureResponsibleUnitDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureResponsibleUnitRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureResponsibleUnitListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureResponsibleUnitRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureResponsibleUnitDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureResponsibleUnitRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureResponsibleUnitComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
