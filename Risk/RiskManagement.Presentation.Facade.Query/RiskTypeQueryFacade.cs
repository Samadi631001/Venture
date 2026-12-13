namespace RiskManagement;
public class RiskTypeQueryFacade(RiskTypeQuery query) : IRiskTypeQueryFacade
{
    public Task<List<RiskType>> List(Guid p,CancellationToken ct) => query.Handle(new(p),ct);
}
