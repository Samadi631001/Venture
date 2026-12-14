using RiskManagement.Domain.IdentificationControlCommentAgg;
using RiskManagement.Domain.IdentificationManagementCommentAgg;
using RiskManagement.Domain.InternalRiskTypeAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskIdentificationAgg;

public class RiskIdentification : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskIdentification() { }

    public RiskIdentification(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskIdentification values)
    {
        RiskDetailId = values.RiskDetailId;
        RiskHeaderId = values.RiskHeaderId;
        LocationType = values.LocationType;
        Comment = values.Comment;
        TimeRisk = values.TimeRisk;
        Identity = values.Identity;
        Date = values.Date;
        InternalRiskTypeIds = values.InternalRiskTypeIds;
        InternalRiskApproachIds = values.InternalRiskApproachIds;
        InternalRiskTypeId = values.InternalRiskTypeId;
        Modified(creator);
    }

    public int? RiskDetailId { get; set; }
    public int? RiskHeaderId { get; set; }
    public short? LocationType { get; set; }
    public string? Comment { get; set; }
    public string? TimeRisk { get; set; }
    public string? Identity { get; set; }
    public string? Date { get; set; }
    public string? InternalRiskTypeIds { get; set; }
    public string? InternalRiskApproachIds { get; set; }
    public int? InternalRiskTypeId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskDetail? RiskDetail { get; set; }
    public RiskHeader? RiskHeader { get; set; }
    public InternalRiskType? InternalRiskType { get; set; }
    public List<IdentificationControlComment> IdentificationControlComments { get; set; } = [];
    public List<IdentificationManagementComment> IdentificationManagementComments { get; set; } = [];
}
