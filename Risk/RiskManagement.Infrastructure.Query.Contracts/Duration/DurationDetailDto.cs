namespace RiskManagement.Infrastructure.Query.Contracts.Duration;

public class DurationDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? DurationDescription { get; set; }
    public int? DurationNumber { get; set; }
    public short? VentureType { get; set; }
}
