using RiskManagement.Domain.RiskHeaderAgg;
using Epc.Domain;

namespace RiskManagement.Domain.RiskConversionAgg;

public class RiskConversion : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public RiskConversion() { }

    public RiskConversion(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, RiskConversion values)
    {
        Type = values.Type;
        Description = values.Description;
        Probability = values.Probability;
        Consequence = values.Consequence;
        MitigationActions = values.MitigationActions;
        RiskHeaderId = values.RiskHeaderId;
        Comment = values.Comment;
        PriorMitigationActions = values.PriorMitigationActions;
        Modified(creator);
    }

    public string? Type { get; set; }
    public string? Description { get; set; }
    public string? Probability { get; set; }
    public string? Consequence { get; set; }
    public string? MitigationActions { get; set; }
    public int? RiskHeaderId { get; set; }
    public string? Comment { get; set; }
    public string? PriorMitigationActions { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public RiskHeader? RiskHeader { get; set; }
}
