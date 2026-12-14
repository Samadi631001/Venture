using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskGradeAgg;
using Epc.Domain;
namespace RiskManagement.Domain.ProbabilityAgg;

public class Probability : AuditableAggregateRootBase<int>, IAggregateRoot
{
    private Probability() { }
    public Probability(Guid creator, Guid position, string Title, string Abbreviation, string? LatinDesc, string? Comment) : base(creator)
    {
        if (position == Guid.Empty) throw new ArgumentException(nameof(position));
        PositionGuid = position;
        SetValues(Title, Abbreviation, LatinDesc, Comment);
    }

    public void Edit(Guid actor, string Title, string Abbreviation, string? LatinDesc, string? Comment)
    {
        SetValues(Title, Abbreviation, LatinDesc, Comment);
        Revision++;
        Modified(actor);
    }

    private void SetValues(string Title, string Abbreviation, string? LatinDesc, string? Comment)
    {
        this.Title = Title.Trim();
        this.Abbreviation = Abbreviation;
        this.LatinDesc = LatinDesc;
        this.Comment = Comment;
    }

    public Guid PositionGuid { get; private set; }
    public long Revision { get; private set; } = 1;
    public int? LegacyId { get; private set; }
    public bool HasLegacyReferences { get; private set; }
    public void MarkImported(int id, bool referenced)
    {
        LegacyId = id;
        HasLegacyReferences = referenced;
    }
    public string Title { get; private set; } = null!;
    public string Abbreviation { get; private set; } = null!;
    public string? LatinDesc { get; private set; }
    public string? Comment { get; private set; }
    public List<RiskGrade> RiskGrades { get; set; } = [];
    public List<RiskDetail> RiskDetails { get; set; } = [];
    public List<RiskAnalysis> RiskAnalyses { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogs { get; set; } = [];
}
