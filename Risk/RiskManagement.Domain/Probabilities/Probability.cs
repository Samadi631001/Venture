namespace RiskManagement;
public record Probability(int Id, string Title, long Revision, string Abbreviation, string? LatinDesc, string? Comment);
public interface IProbabilityRepository
{
    Task<int?> Save(Guid position, Probability item, CancellationToken ct);
    Task<bool> Remove(Guid position, int id, long revision, CancellationToken ct);
}
