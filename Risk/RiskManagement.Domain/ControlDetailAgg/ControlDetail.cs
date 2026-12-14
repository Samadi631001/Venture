using RiskManagement.Domain.ControlHeaderAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ControlDetailAgg;

public class ControlDetail : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ControlDetail() { }

    public ControlDetail(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ControlDetail values)
    {
        ControlHeaderId = values.ControlHeaderId;
        StartDate = values.StartDate;
        EndDate = values.EndDate;
        ProjectDetailId = values.ProjectDetailId;
        Description = values.Description;
        Resources = values.Resources;
        ExecutorPositionGuid = values.ExecutorPositionGuid;
        Modified(creator);
    }

    public int? ControlHeaderId { get; set; }
    public string? StartDate { get; set; }
    public string? EndDate { get; set; }
    public int? ProjectDetailId { get; set; }
    public string? Description { get; set; }
    public string? Resources { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? ExecutorPositionGuid { get; set; }
    public ControlHeader? ControlHeader { get; set; }
}
