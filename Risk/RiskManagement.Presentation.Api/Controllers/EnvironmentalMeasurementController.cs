using RiskManagement.Common.Security;
using Epc.Company.Query;
using RiskManagement.Application.Contracts.EnvironmentalMeasurement;
using RiskManagement.Infrastructure.Query.Contracts.EnvironmentalMeasurement;
using RiskManagement.Presentation.Facade.Contracts.EnvironmentalMeasurement;
using Microsoft.AspNetCore.Mvc;
using RiskManagement.Presentation.Api.Filters;

namespace RiskManagement.Presentation.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvironmentalMeasurementController(IEnvironmentalMeasurementCommandFacade commandFacade, IEnvironmentalMeasurementQueryFacade queryFacade) : ControllerBase
    {
        [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
        [HttpPost("Create")]
        public async Task<Result<Guid>> Create([FromBody] CreateEnvironmentalMeasurementDto command) =>
            await commandFacade.Create(command);

        [RequirePermission(Permissions.EnvironmentalMeasurementWrite)]
        [HttpPost("Edit")]
        public async Task<Result<bool>> Edit([FromBody] EditEnvironmentalMeasurementDto command) =>
            await commandFacade.Edit(command);

        [RequirePermission(Permissions.EnvironmentalMeasurementDelete)]
        [HttpPost("Delete/{guid:guid}")]
        public async Task<Result<bool>> Delete(Guid guid, long revision) =>
            await commandFacade.Delete(guid, revision);

        [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
        [HttpGet("GetList")]
        public async Task<Result<List<EnvironmentalMeasurementListDto>>> List() =>
            await queryFacade.List();

        [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
        [HttpGet("GetForEdit/{guid:guid}")]
        public async Task<Result<EnvironmentalMeasurementDetailDto>> GetDetails(Guid guid) =>
            await queryFacade.GetDetails(guid);

        [RequirePermission(Permissions.EnvironmentalMeasurementRead)]
        [HttpGet("GetForCombo")]
        public async Task<Result<List<EnvironmentalMeasurementComboDto>>> GetForCombo() =>
            await queryFacade.GetForCombo();
    }
}
