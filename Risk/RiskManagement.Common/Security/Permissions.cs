namespace RiskManagement.Common.Security;
public static class Permissions
{
    public const string RiskTypeRead = "RiskType.Read";
    public const string RiskTypeWrite = "RiskType.Write";
    public const string RiskTypeDelete = "RiskType.Delete";
    public const string ProbabilityRead = "Probability.Read";
    public const string ProbabilityWrite = "Probability.Write";
    public const string ProbabilityDelete = "Probability.Delete";
    public const string ConsequenceRead = "Consequence.Read";
    public const string ConsequenceWrite = "Consequence.Write";
    public const string ConsequenceDelete = "Consequence.Delete";
    public static IReadOnlyList<string> All { get; } = [RiskTypeRead, RiskTypeWrite, RiskTypeDelete, ProbabilityRead, ProbabilityWrite, ProbabilityDelete, ConsequenceRead, ConsequenceWrite, ConsequenceDelete];
}
