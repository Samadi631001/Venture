using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ProcessPeriodAgg;

public class ProcessPeriod : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ProcessPeriod() { }

    public ProcessPeriod(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ProcessPeriod values)
    {
        Description = values.Description;
        FormDefinitionId = values.FormDefinitionId;
        Modified(creator);
    }

    public string? Description { get; set; }
    public int? FormDefinitionId { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public FormDefinition? FormDefinition { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public List<Venture> Ventures { get; set; } = [];
    public List<RiskAnalysis> RiskAnalyses { get; set; } = [];
    public List<JobHazard> JobHazards { get; set; } = [];
    public List<RiskHeader> RiskHeaders { get; set; } = [];
    public List<ControlHeader> ControlHeaders { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogs { get; set; } = [];
}
