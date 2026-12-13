using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class RiskTypeQuery(RiskManagementQueryContext db)
{
    public Task<List<RiskType>> Handle(GetRiskTypes request, CancellationToken ct) =>
        db.RiskTypes.Where(x => x.PositionGuid == request.Position)
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Select(x => new RiskType(x.Id, x.Title, x.Revision, x.UnitGuid))
            .ToListAsync(ct);
}
