namespace RiskManagement.Domain.ProcessDorehHdrAgg;

public sealed class ProcessDorehHdr : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public int? TblFormsFkey { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
