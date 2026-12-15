using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.Probability;
using RiskManagement.Infrastructure.Query.Contracts.Probability;
using RiskManagement.Presentation.Facade.Contracts.Probability;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProbabilityController(IProbabilityCommandFacade commandFacade, IProbabilityQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.ProbabilityWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateProbabilityDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.ProbabilityWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditProbabilityDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.ProbabilityDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.ProbabilityRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<ProbabilityListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.ProbabilityRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<ProbabilityDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.ProbabilityRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<ProbabilityComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
