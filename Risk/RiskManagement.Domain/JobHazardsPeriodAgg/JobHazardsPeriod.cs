namespace RiskManagement.Domain.JobHazardsPeriodAgg;

public sealed class JobHazardsPeriod : IPositionRecord
{
    public int Id { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public bool? ClosePeriod { get; set; }
    public string? PeriodDesc { get; set; }
    public bool? IsDisplay { get; set; }
    public int? JobHazardsPeriodId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
}
