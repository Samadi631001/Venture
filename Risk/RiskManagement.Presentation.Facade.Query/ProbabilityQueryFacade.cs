namespace RiskManagement;
public class ProbabilityQueryFacade(ProbabilityQuery query) : IProbabilityQueryFacade
{
    public Task<List<Probability>> List(Guid p,CancellationToken ct) => query.Handle(new(p),ct);
}
