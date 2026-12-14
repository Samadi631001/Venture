namespace RiskManagement.Infrastructure.Query.Contracts.VentureResponsibleUnit;

public class VentureResponsibleUnitListDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? VentureResponsibilityId { get; set; }
    public Guid? UnitGuid { get; set; }
}
