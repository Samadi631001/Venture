namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateAspect;

public class EnvironmentalTemplateAspectDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? TableId { get; set; }
    public int? EnvironmentalTemplateActivityId { get; set; }
    public byte? ProcessType { get; set; }
}
