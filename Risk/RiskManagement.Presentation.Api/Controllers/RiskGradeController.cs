using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.RiskGrade;
using RiskManagement.Infrastructure.Query.Contracts.RiskGrade;
using RiskManagement.Presentation.Facade.Contracts.RiskGrade;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RiskGradeController(IRiskGradeCommandFacade commandFacade, IRiskGradeQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.RiskGradeWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateRiskGradeDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.RiskGradeWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditRiskGradeDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.RiskGradeDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.RiskGradeRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<RiskGradeListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.RiskGradeRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<RiskGradeDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.RiskGradeRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<RiskGradeComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();

        [RequirePermission(Permissions.RiskGradeRead)]
        [HttpGet("GetMatrix")]
        public async Task<Result<List<RiskGradeMatrixDto>>> GetMatrix() =>
            await queryFacade.GetMatrix();
    }
}
