namespace RiskManagement.Infrastructure.Query.Contracts.RiskType;

public class RiskTypeDetailDto
{
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string Title { get; set; } = null!;
    public Guid UnitGuid { get; set; }
    public int IsActive { get; set; }
    public DateTime Created { get; set; }
}
