namespace RiskManagement.Infrastructure.Query.Contracts.VentureRelation;

public class VentureRelationDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public string? RelationName { get; set; }
    public Guid? UnitGuid { get; set; }
}
