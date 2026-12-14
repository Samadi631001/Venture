using RiskManagement.Domain.RiskIdentificationAgg;
using Epc.Domain;

namespace RiskManagement.Domain.IdentificationManagementCommentAgg;

public class IdentificationManagementComment : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public IdentificationManagementComment() { }

    public IdentificationManagementComment(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, IdentificationManagementComment values)
    {
        Description = values.Description;
        RiskIdentificationId = values.RiskIdentificationId;
        Modified(creator);
    }

    public string? Description { get; set; }
    public int? RiskIdentificationId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskIdentification? RiskIdentification { get; set; }
}
