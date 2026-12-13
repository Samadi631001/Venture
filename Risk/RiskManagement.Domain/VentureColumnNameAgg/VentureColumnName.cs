namespace RiskManagement.Domain.VentureColumnNameAgg;

public sealed class VentureColumnName : IPositionRecord
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int? TblFormsId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
