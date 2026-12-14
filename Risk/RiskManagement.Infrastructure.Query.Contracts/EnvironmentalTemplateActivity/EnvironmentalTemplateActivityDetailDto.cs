namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateActivity;

public class EnvironmentalTemplateActivityDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? EnvironmentalActivityId { get; set; }
    public int? EnvironmentalTemplateUnitId { get; set; }
    public Guid? UnitGuid { get; set; }
}
