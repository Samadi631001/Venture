using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportLayout;
using RiskManagement.Infrastructure.Query.Contracts.ImportLayout;
using RiskManagement.Presentation.Facade.Contracts.ImportLayout;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportLayoutController(IImportLayoutCommandFacade commandFacade, IImportLayoutQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ImportLayoutWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateImportLayoutDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ImportLayoutWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditImportLayoutDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ImportLayoutDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ImportLayoutRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ImportLayoutListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ImportLayoutRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ImportLayoutDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ImportLayoutRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ImportLayoutComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
