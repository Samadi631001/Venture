namespace RiskManagement.Domain.AffectDomainAgg;

public sealed class AffectDomain : IPositionRecord
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
