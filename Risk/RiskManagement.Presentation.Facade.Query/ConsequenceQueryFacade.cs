namespace RiskManagement;
public class ConsequenceQueryFacade(ConsequenceQuery query) : IConsequenceQueryFacade
{
    public Task<List<Consequence>> List(Guid p,CancellationToken ct) => query.Handle(new(p),ct);
}
