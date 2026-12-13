namespace RiskManagement.Domain.JobHazardsAgentAgg;

public sealed class JobHazardsAgent : IPositionRecord
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public int? JobHazardsHdrId { get; set; }
    public short? Model { get; set; }
    public string? CreationDate { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
}
