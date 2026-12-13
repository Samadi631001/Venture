namespace RiskManagement.Domain.ControlHeaderAgg;

public sealed class ControlHeader : IPositionRecord
{
    public int Id { get; set; }
    public string? Date { get; set; }
    public int? ProjectFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public int? Number { get; set; }
    public int? RiskDtlFkey { get; set; }
    public int? RiskHdrFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
