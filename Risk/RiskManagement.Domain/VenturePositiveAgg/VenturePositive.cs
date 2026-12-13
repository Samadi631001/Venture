namespace RiskManagement.Domain.VenturePositiveAgg;

public sealed class VenturePositive : IPositionRecord
{
    public int Id { get; set; }
    public int? VentureFkey { get; set; }
    public string? Desc { get; set; }
    public short? VenturePtype { get; set; }
    public string? CreationDate { get; set; }
    public int? PositiveRiskTypeInsideId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
