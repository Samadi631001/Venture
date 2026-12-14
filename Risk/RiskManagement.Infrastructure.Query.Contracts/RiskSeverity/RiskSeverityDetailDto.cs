namespace RiskManagement.Infrastructure.Query.Contracts.RiskSeverity;

public class RiskSeverityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public string? Abbreviation { get; set; }
    public int? ApproachId { get; set; }
    public bool? IsFormIdentity { get; set; }
}
