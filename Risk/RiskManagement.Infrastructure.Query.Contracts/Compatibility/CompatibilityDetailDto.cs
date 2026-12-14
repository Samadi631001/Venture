namespace RiskManagement.Infrastructure.Query.Contracts.Compatibility;

public class CompatibilityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? CompatibilityDescription { get; set; }
    public int? CompatibilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
