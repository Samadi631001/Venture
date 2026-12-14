namespace RiskManagement.Infrastructure.Query.Contracts.VentureControlStatus;

public class VentureControlStatusListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Description { get; set; }
}
