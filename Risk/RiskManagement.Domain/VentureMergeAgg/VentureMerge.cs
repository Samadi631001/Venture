namespace RiskManagement.Domain.VentureMergeAgg;

public sealed class VentureMerge : IPositionRecord
{
    public int Id { get; set; }
    public int? VentureFkey { get; set; }
    public int? Fkey { get; set; }
    public string? CreationDate { get; set; }
    public int? LastFlwProcBoxFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
