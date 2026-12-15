using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.HazardType;
using RiskManagement.Infrastructure.Query.Contracts.HazardType;
using RiskManagement.Presentation.Facade.Contracts.HazardType;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HazardTypeController(IHazardTypeCommandFacade commandFacade, IHazardTypeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.HazardTypeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateHazardTypeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.HazardTypeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditHazardTypeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.HazardTypeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.HazardTypeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<HazardTypeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.HazardTypeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<HazardTypeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.HazardTypeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<HazardTypeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
