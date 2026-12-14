namespace RiskManagement.Infrastructure.Query.Contracts.Impact;

public class ImpactDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
}
