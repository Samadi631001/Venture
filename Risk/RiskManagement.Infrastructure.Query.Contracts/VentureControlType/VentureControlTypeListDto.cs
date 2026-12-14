namespace RiskManagement.Infrastructure.Query.Contracts.VentureControlType;

public class VentureControlTypeListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? ControlDescription { get; set; }
}
