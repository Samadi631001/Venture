using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.VentureAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VenturePositiveFactorAgg;

public class VenturePositiveFactor : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VenturePositiveFactor() { }

    public VenturePositiveFactor(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VenturePositiveFactor values)
    {
        VentureId = values.VentureId;
        Description = values.Description;
        VenturePtype = values.VenturePtype;
        CreationDate = values.CreationDate;
        PositiveRiskTypeInsideId = values.PositiveRiskTypeInsideId;
        Modified(creator);
    }

    public int? VentureId { get; set; }
    public string? Description { get; set; }
    public short? VenturePtype { get; set; }
    public string? CreationDate { get; set; }
    public int? PositiveRiskTypeInsideId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Venture? Venture { get; set; }
    public InternalRiskType? PositiveRiskTypeInside { get; set; }
}
