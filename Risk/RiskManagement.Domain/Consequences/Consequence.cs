namespace RiskManagement;
public record Consequence(int Id, string Title, long Revision, int? Number, string? LatinDesc, string? Comment);
public interface IConsequenceRepository
{
    Task<int?> Save(Guid position, Consequence item, CancellationToken ct);
    Task<bool> Remove(Guid position, int id, long revision, CancellationToken ct);
}
