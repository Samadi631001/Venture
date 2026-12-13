using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class ConsequenceQuery(RiskManagementQueryContext db)
{
    public Task<List<Consequence>> Handle(GetConsequences request, CancellationToken ct) =>
        db.Consequences.Where(x => x.PositionGuid == request.Position)
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Select(x => new Consequence(x.Id, x.Title, x.Revision, x.Number, x.LatinDesc, x.Comment))
            .ToListAsync(ct);
}
