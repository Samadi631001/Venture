namespace RiskManagement.Domain.ProcessDorehDtlAgg;

public sealed class ProcessDorehDtl : IPositionRecord
{
    public int Id { get; set; }
    public int? ProcessDorehHdrFkey { get; set; }
    public int? FlwProcessBoxFkey { get; set; }
    public int? Step { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
