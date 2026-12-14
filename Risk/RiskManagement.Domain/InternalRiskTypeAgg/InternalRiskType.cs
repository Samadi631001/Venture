using RiskManagement.Domain.RiskIdentificationAgg;
using RiskManagement.Domain.RiskRecordAgg;
using RiskManagement.Domain.VentureAgentAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VenturePositiveFactorAgg;
using Epc.Domain;

namespace RiskManagement.Domain.InternalRiskTypeAgg;

public class InternalRiskType : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public InternalRiskType() { }

    public InternalRiskType(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, InternalRiskType values)
    {
        Description = values.Description;
        Type = values.Type;
        RiskGroupName = values.RiskGroupName;
        Comment1 = values.Comment1;
        Comment2 = values.Comment2;
        Modified(creator);
    }

    public string? Description { get; set; }
    public short? Type { get; set; }
    public string? RiskGroupName { get; set; }
    public string? Comment1 { get; set; }
    public string? Comment2 { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<Venture> Ventures { get; set; } = [];
    public List<RiskRecord> RiskRecords { get; set; } = [];
    public List<RiskIdentification> RiskIdentifications { get; set; } = [];
    public List<VentureAgent> VentureAgents { get; set; } = [];
    public List<VenturePositiveFactor> VenturePositiveFactors { get; set; } = [];
}
