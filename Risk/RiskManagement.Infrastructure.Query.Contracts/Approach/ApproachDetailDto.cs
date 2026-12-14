namespace RiskManagement.Infrastructure.Query.Contracts.Approach;

public class ApproachDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public short? ProcessType { get; set; }
}
