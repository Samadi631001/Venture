using RiskManagement.Domain.RiskAnalysisAgg;
using RiskManagement.Domain.RiskAnalysisLogAgg;
using RiskManagement.Domain.RiskDetailAgg;
using RiskManagement.Domain.RiskGradeAgg;
using Epc.Domain;
namespace RiskManagement.Domain.ConsequenceAgg;

public class Consequence : AuditableAggregateRootBase<int>, IAggregateRoot
{
    private Consequence() { }
    public Consequence(Guid creator, Guid position, string Title, int Number, string? LatinDesc, string? Comment) : base(creator)
    {
        if (position == Guid.Empty) throw new ArgumentException(nameof(position));
        PositionGuid = position;
        SetValues(Title, Number, LatinDesc, Comment);
    }

    public void Edit(Guid actor, string Title, int Number, string? LatinDesc, string? Comment)
    {
        SetValues(Title, Number, LatinDesc, Comment);
        Revision++;
        Modified(actor);
    }

    private void SetValues(string Title, int Number, string? LatinDesc, string? Comment)
    {
        this.Title = Title.Trim();
        this.Number = Number;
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
    public int Number { get; private set; }
    public string? LatinDesc { get; private set; }
    public string? Comment { get; private set; }
    public List<RiskGrade> RiskGrades { get; set; } = [];
    public List<RiskDetail> RiskDetails { get; set; } = [];
    public List<RiskAnalysis> RiskAnalyses { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogsByConsequenceBefore { get; set; } = [];
    public List<RiskAnalysisLog> RiskAnalysisLogsByConsequenceAfter { get; set; } = [];
}
