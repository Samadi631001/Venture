namespace RiskManagement.Infrastructure.Query.Contracts.VentureResponse;

public class VentureResponseDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? ResponseDescription { get; set; }
    public short? ResponseType { get; set; }
}
