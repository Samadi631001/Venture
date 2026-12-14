namespace RiskManagement.Infrastructure.Query.Contracts.EnvironmentalTemplateUnit;

public class EnvironmentalTemplateUnitDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public short ProcessType { get; set; }
    public Guid? UnitGuid { get; set; }
}
