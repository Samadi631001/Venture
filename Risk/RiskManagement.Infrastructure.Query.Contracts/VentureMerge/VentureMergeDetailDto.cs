namespace RiskManagement.Infrastructure.Query.Contracts.VentureMerge;

public class VentureMergeDetailDto
{
    public int Id { get; set; }
    public Guid Guid { get; set; }
    public long Revision { get; set; }
    public int? VentureId { get; set; }
    public int? RelatedId { get; set; }
    public string? CreationDate { get; set; }
    public int? LastProcessStepId { get; set; }
}
