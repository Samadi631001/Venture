namespace RiskManagement.Infrastructure.Query.Contracts.DominoEffect;

public class DominoEffectListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? Title { get; set; }
    public int? Score { get; set; }
    public short? VentureType { get; set; }
}
