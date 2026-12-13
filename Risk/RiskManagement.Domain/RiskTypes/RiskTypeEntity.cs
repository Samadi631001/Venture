namespace RiskManagement;
public sealed class RiskTypeEntity
{
    public int Id { get; set; }
    public Guid PositionGuid { get; set; }
    public string Title { get; set; } = null!;
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public bool HasLegacyReferences { get; set; }
    public Guid UnitGuid { get; set; }
}
