using RiskManagement.Domain.ProcessStepAgg;
using RiskManagement.Domain.VentureAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureMergeAgg;

public class VentureMerge : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureMerge() { }

    public VentureMerge(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureMerge values)
    {
        VentureId = values.VentureId;
        RelatedId = values.RelatedId;
        CreationDate = values.CreationDate;
        LastProcessStepId = values.LastProcessStepId;
        Modified(creator);
    }

    public int? VentureId { get; set; }
    public int? RelatedId { get; set; }
    public string? CreationDate { get; set; }
    public int? LastProcessStepId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Venture? Related { get; set; }
    public Venture? Venture { get; set; }
    public ProcessStep? LastProcessStep { get; set; }
}
