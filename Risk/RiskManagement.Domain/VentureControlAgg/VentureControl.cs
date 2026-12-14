using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureControlStatusAgg;
using RiskManagement.Domain.VentureControlTypeAgg;
using Epc.Domain;

namespace RiskManagement.Domain.VentureControlAgg;

public class VentureControl : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public VentureControl() { }

    public VentureControl(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, VentureControl values)
    {
        JobHazardId = values.JobHazardId;
        EnvironmentalAssessmentDetailId = values.EnvironmentalAssessmentDetailId;
        VentureId = values.VentureId;
        Description = values.Description;
        Comment = values.Comment;
        VentureControlStatusId = values.VentureControlStatusId;
        Number = values.Number;
        ControlStatusDescription = values.ControlStatusDescription;
        CreationDate = values.CreationDate;
        VentureControlTypeId = values.VentureControlTypeId;
        VentureRelationList = values.VentureRelationList;
        DuplicatedId = values.DuplicatedId;
        ActionDate = values.ActionDate;
        FormDefinitionId = values.FormDefinitionId;
        LeadUnitGuid = values.LeadUnitGuid;
        Modified(creator);
    }

    public int? JobHazardId { get; set; }
    public int? EnvironmentalAssessmentDetailId { get; set; }
    public int? VentureId { get; set; }
    public string? Description { get; set; }
    public string? Comment { get; set; }
    public int? VentureControlStatusId { get; set; }
    public string? Number { get; set; }
    public string? ControlStatusDescription { get; set; }
    public string? CreationDate { get; set; }
    public int? VentureControlTypeId { get; set; }
    public string? VentureRelationList { get; set; }
    public int? DuplicatedId { get; set; }
    public string? ActionDate { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? LeadUnitGuid { get; set; }
    public Venture? Venture { get; set; }
    public VentureControlStatus? VentureControlStatus { get; set; }
    public VentureControlType? VentureControlType { get; set; }
    public FormDefinition? FormDefinition { get; set; }
    public JobHazardAgg.JobHazard? JobHazard { get; set; }
    public EnvironmentalAssessmentDetailAgg.EnvironmentalAssessmentDetail? EnvironmentalAssessmentDetail { get; set; }
}
