namespace RiskManagement.Domain.VentureControliAgg;

public sealed class VentureControli : IPositionRecord
{
    public int Id { get; set; }
    public int? VentureFkey { get; set; }
    public string? Desc { get; set; }
    public string? Comment { get; set; }
    public int? VentureControliStateFkey { get; set; }
    public string? Number { get; set; }
    public string? VentureControliStateDesc { get; set; }
    public string? CreationDate { get; set; }
    public int? VentureControliTypeFkey { get; set; }
    public string? VentureRelationList { get; set; }
    public int? DuplicatedFkey { get; set; }
    public string? DateAction { get; set; }
    public int? TblFormsId { get; set; }
    public Guid PositionGuid { get; set; }
    public Guid Guid { get; set; } = Guid.NewGuid();
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? CreatedByUserGuid { get; set; }
    public Guid? LeadUnitGuid { get; set; }
}
