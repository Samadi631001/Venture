namespace RiskManagement.Infrastructure.Query.Contracts.VenturePositiveFactor;

public class VenturePositiveFactorDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? VentureId { get; set; }
    public string? Description { get; set; }
    public short? VenturePtype { get; set; }
    public string? CreationDate { get; set; }
    public int? PositiveRiskTypeInsideId { get; set; }
}
