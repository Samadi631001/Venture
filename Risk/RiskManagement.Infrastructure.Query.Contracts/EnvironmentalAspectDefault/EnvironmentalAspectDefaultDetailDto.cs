namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalAspectDefault;

public class EnvironmentalAspectDefaultDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public double? Value { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public string? Series { get; set; }
}
