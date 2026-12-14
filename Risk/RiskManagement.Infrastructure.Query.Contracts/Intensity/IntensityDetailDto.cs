namespace RiskManagement.Infrastructure.Query.Contracts.Intensity;

public class IntensityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? IntensityFactor { get; set; }
    public string? IntensityTitle { get; set; }
    public string? IntensityRange { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
