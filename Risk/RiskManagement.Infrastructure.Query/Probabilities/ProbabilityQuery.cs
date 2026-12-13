using Microsoft.EntityFrameworkCore;
namespace RiskManagement;
public sealed class ProbabilityQuery(RiskManagementQueryContext db)
{
    public Task<List<Probability>> Handle(GetProbabilities request, CancellationToken ct) =>
        db.Probabilities.Where(x => x.PositionGuid == request.Position)
            .OrderBy(x => x.Title).ThenBy(x => x.Id)
            .Select(x => new Probability(x.Id, x.Title, x.Revision, x.Abbreviation, x.LatinDesc, x.Comment))
            .ToListAsync(ct);
}
