namespace RiskManagement.Domain.VentureAgentAgg;

public sealed class VentureAgent : IPositionRecord
{
    public int Id { get; set; }
    public string? Desc { get; set; }
    public int? VentureFkey { get; set; }
    public int? AgentRiskTypeInsideId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
