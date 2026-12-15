using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.ImportField;
using RiskManagement.Infrastructure.Query.Contracts.ImportField;
using RiskManagement.Presentation.Facade.Contracts.ImportField;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ImportFieldController(IImportFieldCommandFacade commandFacade, IImportFieldQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ImportFieldWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateImportFieldDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ImportFieldWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditImportFieldDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ImportFieldDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ImportFieldRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ImportFieldListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ImportFieldRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ImportFieldDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ImportFieldRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ImportFieldComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
