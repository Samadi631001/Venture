namespace RiskManagement.Infrastructure.Query.Contracts.HazardType;

public class HazardTypeListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Title { get; set; }
}
