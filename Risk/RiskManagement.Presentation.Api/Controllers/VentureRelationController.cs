using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VentureRelation;
using RiskManagement.Infrastructure.Query.Contracts.VentureRelation;
using RiskManagement.Presentation.Facade.Contracts.VentureRelation;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VentureRelationController(IVentureRelationCommandFacade commandFacade, IVentureRelationQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VentureRelationWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVentureRelationDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VentureRelationWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVentureRelationDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VentureRelationDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VentureRelationRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VentureRelationListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VentureRelationRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VentureRelationDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VentureRelationRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VentureRelationComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
