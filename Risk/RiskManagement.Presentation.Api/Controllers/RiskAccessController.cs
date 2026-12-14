using Microsoft.AspNetCore.Mvc;
using RiskManagement.Infrastructure.Configuration;
using RiskManagement.Presentation.Api.Filters;
using Epc.Company.Query;
namespace RiskManagement.Presentation.Api.Controllers;
[ApiController, Route("api/[controller]")]
public class RiskAccessController(PositionContext current, IUserManagement directory) : ControllerBase
{
    [HttpGet("Positions")]
    public async Task<IActionResult> Positions(CancellationToken ct) =>
        current.UserGuid == Guid.Empty || current.Active == Guid.Empty ? Forbid() :
        Ok(Result<IdentityRow[]>.EmptyMessage(await directory.Positions(current.UserGuid,current.Active,ct)));

    [HttpGet("OrganizationPositions")]
    [RequirePermission("Workflow.Read", "ControlDetail.Read")]
    public async Task<Result<PositionUnitHelper[]>> OrganizationPositions(
        [FromServices] IOrganizationDirectory organization, CancellationToken ct) =>
        Result<PositionUnitHelper[]>.EmptyMessage(await organization.GetPositionsAsync(ct));

    [HttpGet("Units")]
    [RequirePermission("EnvironmentalAssessment.Read",
        "EnvironmentalTemplateActivity.Read",
        "EnvironmentalTemplateUnit.Read",
        "JobHazard.Read",
        "RiskHeader.Read",
        "RiskRecord.Read",
        "RiskType.Read",
        "Venture.Read",
        "VentureControl.Read",
        "VentureRelation.Read",
        "VentureResponsibleUnit.Read")]
    public async Task<Result<UnitView[]>> Units(CancellationToken ct) =>
        Result<UnitView[]>.EmptyMessage(await directory.Units(ct));

    [HttpGet("Permissions")]
    public async Task<string[]> Permissions()
    {
        var granted = new List<string>();
        foreach (var permission in Common.Security.Permissions.All)
            if (await current.IsGrantedAsync([permission])) granted.Add(permission);
        return granted.ToArray();
    }
}
