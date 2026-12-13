namespace RiskManagement.Domain.VentureControliStateAgg;

public sealed class VentureControliState : IPositionRecord
{
    public int Id { get; set; }
    public string? Description { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
