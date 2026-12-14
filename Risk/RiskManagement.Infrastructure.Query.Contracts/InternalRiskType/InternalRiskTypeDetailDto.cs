namespace RiskManagement.Infrastructure.Query.Contracts.InternalRiskType;

public class InternalRiskTypeDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public short? Type { get; set; }
    public string? RiskGroupName { get; set; }
    public string? Comment1 { get; set; }
    public string? Comment2 { get; set; }
}
