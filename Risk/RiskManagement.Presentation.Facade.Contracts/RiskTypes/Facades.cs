namespace RiskManagement;
public interface IRiskTypeQueryFacade { Task<List<RiskType>> List(Guid p, CancellationToken ct); }
public interface IRiskTypeCommandFacade
{
    Task<int?> Save(Guid p, RiskType item, CancellationToken ct);
    Task<bool> Delete(Guid p, int id, long revision, CancellationToken ct);
}
