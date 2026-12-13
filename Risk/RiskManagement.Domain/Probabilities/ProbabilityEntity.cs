namespace RiskManagement;
public sealed class ProbabilityEntity
{
    public int Id { get; set; }
    public Guid PositionGuid { get; set; }
    public string Title { get; set; } = null!;
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public bool HasLegacyReferences { get; set; }
    public string Abbreviation { get; set; } = null!;
    public string? LatinDesc { get; set; }
    public string? Comment { get; set; }
}
