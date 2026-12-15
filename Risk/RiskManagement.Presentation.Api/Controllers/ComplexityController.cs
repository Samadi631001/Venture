using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Complexity;
using RiskManagement.Infrastructure.Query.Contracts.Complexity;
using RiskManagement.Presentation.Facade.Contracts.Complexity;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ComplexityController(IComplexityCommandFacade commandFacade, IComplexityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ComplexityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateComplexityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ComplexityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditComplexityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ComplexityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ComplexityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ComplexityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ComplexityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ComplexityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ComplexityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ComplexityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
