namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalEffectLink;

public class EnvironmentalEffectLinkDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? TableValueId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public short? Type { get; set; }
}
