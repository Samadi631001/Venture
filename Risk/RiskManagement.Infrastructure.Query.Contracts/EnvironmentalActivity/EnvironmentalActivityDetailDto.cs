namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalActivity;

public class EnvironmentalActivityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
    public bool? Exception { get; set; }
    public short? ProcessType { get; set; }
}
