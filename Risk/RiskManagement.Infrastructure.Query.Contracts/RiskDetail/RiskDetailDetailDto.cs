namespace RiskManagement.Infrastructure.Query.Contracts.RiskDetail;

public class RiskDetailDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? RiskHeaderId { get; set; }
    public string? Description { get; set; }
    public int? RiskTypeId { get; set; }
    public int? ConsequenceId { get; set; }
    public int? ProbabilityId { get; set; }
    public int? ExternalFormId { get; set; }
    public short? AmelType { get; set; }
    public string? ApproachIds { get; set; }
}
