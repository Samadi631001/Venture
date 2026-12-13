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

    [HttpGet("Units"), RequirePermission("RiskType.Read")]
    public async Task<Result<UnitView[]>> Units(CancellationToken ct) =>
        Result<UnitView[]>.EmptyMessage(await directory.Units(ct));

    [HttpGet("Permissions")]
    public async Task<string[]> Permissions()
    {
        var granted = new List<string>();
        foreach (var name in new[]{"RiskType","Probability","Consequence"})
        foreach (var operation in new[]{"Read","Write","Delete"})
        {
            var permission = $"{name}.{operation}";
            if (await current.IsGrantedAsync([permission])) granted.Add(permission);
        }
        return granted.ToArray();
    }
}
