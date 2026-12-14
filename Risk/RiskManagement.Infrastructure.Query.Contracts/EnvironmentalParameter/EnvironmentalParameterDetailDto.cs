namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalParameter;

public class EnvironmentalParameterDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? Parent { get; set; }
    public int? LevelNo { get; set; }
    public int? Code { get; set; }
    public bool? IsLastLevel { get; set; }
    public string? Title { get; set; }
    public double? Score { get; set; }
    public string? TotalCode { get; set; }
    public string? PollutantTitle { get; set; }
    public string? MeasuringUnit { get; set; }
    public string? AcceptableLimit { get; set; }
}
