namespace RiskManagement.Infrastructure.Query.Contracts.RiskConversion;

public class RiskConversionDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Type { get; set; }
    public string? Description { get; set; }
    public string? Probability { get; set; }
    public string? Consequence { get; set; }
    public string? MitigationActions { get; set; }
    public int? RiskHeaderId { get; set; }
    public string? Comment { get; set; }
    public string? PriorMitigationActions { get; set; }
}
