using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Impact;
using RiskManagement.Infrastructure.Query.Contracts.Impact;
using RiskManagement.Presentation.Facade.Contracts.Impact;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImpactController(IImpactCommandFacade commandFacade, IImpactQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ImpactWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateImpactDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ImpactWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditImpactDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ImpactDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ImpactRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ImpactListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ImpactRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ImpactDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ImpactRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ImpactComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
