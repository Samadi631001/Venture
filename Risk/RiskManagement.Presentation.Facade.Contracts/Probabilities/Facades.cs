namespace RiskManagement;
public interface IProbabilityQueryFacade { Task<List<Probability>> List(Guid p, CancellationToken ct); }
public interface IProbabilityCommandFacade
{
    Task<int?> Save(Guid p, Probability item, CancellationToken ct);
    Task<bool> Delete(Guid p, int id, long revision, CancellationToken ct);
}
