using Microsoft.AspNetCore.Mvc;
namespace RiskManagement;
public abstract class PositionControllerBase(ActingIdentityResolver resolver) : ControllerBase
{
    static Guid Parse(string? raw) => Guid.TryParse(raw, out var id) ? id : Guid.Empty;
    protected Guid Subject => Parse(User.FindFirst("id")?.Value ?? User.FindFirst("sub")?.Value);
    protected Guid Active => Parse(User.FindFirst("activatedPosition")?.Value);
    protected Task<Guid?> Check(string permission, CancellationToken ct) => resolver.Resolve(Subject, Active,
        Parse(Request.Headers["X-Acting-User"]), Parse(Request.Headers["X-Position-Guid"]), permission, ct);

}
