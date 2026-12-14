namespace RiskManagement.Infrastructure.Query.Contracts.Urgency;

public class UrgencyDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? UrgencyDescription { get; set; }
    public int? UrgencyNumber { get; set; }
    public short? VentureType { get; set; }
}
