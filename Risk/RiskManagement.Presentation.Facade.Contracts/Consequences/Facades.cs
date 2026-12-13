namespace RiskManagement;
public interface IConsequenceQueryFacade { Task<List<Consequence>> List(Guid p, CancellationToken ct); }
public interface IConsequenceCommandFacade
{
    Task<int?> Save(Guid p, Consequence item, CancellationToken ct);
    Task<bool> Delete(Guid p, int id, long revision, CancellationToken ct);
}
