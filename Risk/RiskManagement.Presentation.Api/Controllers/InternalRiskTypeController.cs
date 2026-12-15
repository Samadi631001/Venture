using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.InternalRiskType;
using RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;
using RiskManagement.Presentation.Facade.Contracts.InternalRiskType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InternalRiskTypeController(IInternalRiskTypeCommandFacade commandFacade, IInternalRiskTypeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.InternalRiskTypeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateInternalRiskTypeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.InternalRiskTypeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditInternalRiskTypeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.InternalRiskTypeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.InternalRiskTypeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<InternalRiskTypeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.InternalRiskTypeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<InternalRiskTypeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.InternalRiskTypeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<InternalRiskTypeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
