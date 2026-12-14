namespace RiskManagement.Infrastructure.Query.Contracts.RiskMitigationAction;

public class RiskMitigationActionDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public int? RiskDetailId { get; set; }
    public short? State { get; set; }
}
