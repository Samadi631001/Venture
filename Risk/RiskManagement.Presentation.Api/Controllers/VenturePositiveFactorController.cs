using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.VenturePositiveFactor;
using RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;
using RiskManagement.Presentation.Facade.Contracts.VenturePositiveFactor;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VenturePositiveFactorController(IVenturePositiveFactorCommandFacade commandFacade, IVenturePositiveFactorQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.VenturePositiveFactorWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateVenturePositiveFactorDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.VenturePositiveFactorWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditVenturePositiveFactorDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.VenturePositiveFactorDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.VenturePositiveFactorRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<VenturePositiveFactorListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.VenturePositiveFactorRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<VenturePositiveFactorDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.VenturePositiveFactorRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<VenturePositiveFactorComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
