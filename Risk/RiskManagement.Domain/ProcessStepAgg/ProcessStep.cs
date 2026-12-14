using RiskManagement.Domain.ControlHeaderAgg;
using RiskManagement.Domain.JobHazardAgg;
using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskHeaderAgg;
using RiskManagement.Domain.VentureAgg;
using RiskManagement.Domain.VentureAnalysisAgg;
using RiskManagement.Domain.VentureMergeAgg;
using RiskManagement.Domain.WorkflowAgg;
using Epc.Domain;

namespace RiskManagement.Domain.ProcessStepAgg;

public class ProcessStep : AuditableAggregateRootBase<int>, IAggregateRoot, IPositionRecord
{
    public ProcessStep() { }

    public ProcessStep(Guid creator, Guid positionGuid) : base(creator)
    {
        PositionGuid = positionGuid;
    }

    public void Edit(Guid creator, ProcessStep values)
    {
        FirstDescription = values.FirstDescription;
        SecondDescription = values.SecondDescription;
        Modified(creator);
    }

    public string? FirstDescription { get; set; }
    public string? SecondDescription { get; set; }
    public Guid PositionGuid { get; set; }
    public long Revision { get; set; } = 1;
    public int? LegacyId { get; set; }
    public List<VentureAnalysis> VentureAnalyses { get; set; } = [];
    public List<Venture> Ventures { get; set; } = [];
    public List<VentureMerge> VentureMerges { get; set; } = [];
    public List<RiskAnalysis> RiskAnalyses { get; set; } = [];
    public List<Workflow> Workflows { get; set; } = [];
    public List<JobHazard> JobHazards { get; set; } = [];
    public List<RiskHeader> RiskHeaders { get; set; } = [];
    public List<ControlHeader> ControlHeaders { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogs { get; set; } = [];
}
