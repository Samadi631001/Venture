using RiskManagement.Domain.EnvironmentalAssessmentDetailAgg;
using Epc.Domain;

namespace RiskManagement.Domain.EnvironmentalAssessmentAgg;

public class EnvironmentalAssessment : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public EnvironmentalAssessment() { }

    public EnvironmentalAssessment(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, EnvironmentalAssessment values)
    {
        Date = values.Date;
        Year = values.Year;
        ProcessLevelId = values.ProcessLevelId;
        ProcessType = values.ProcessType;
        SendType = values.SendType;
        FormNumber = values.FormNumber;
        UnitGuid = values.UnitGuid;
        Modified(creator);
    }

    public string? Date { get; set; }
    public int? Year { get; set; }
    public int? ProcessLevelId { get; set; }
    public short ProcessType { get; set; }
    public short? SendType { get; set; }
    public string? FormNumber { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public Guid? UnitGuid { get; set; }
    public List<EnvironmentalAssessmentDetail> EnvironmentalAssessmentDetails { get; set; } = [];
}
