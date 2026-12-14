namespace RiskManagement.Infrastructure.Query.Contracts.VentureProbability;

public class VentureProbabilityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? ProbabilityDescription { get; set; }
    public int? ProbabilityNumber { get; set; }
    public int? VentureColumnId { get; set; }
    public short? VentureType { get; set; }
}
