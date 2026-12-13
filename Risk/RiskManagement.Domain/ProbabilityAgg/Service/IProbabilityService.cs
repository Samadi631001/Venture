namespace RiskManagement.Domain.ProbabilityAgg.Service;
public interface IProbabilityService
{
    Task<bool> IsDuplicate(string value, int exceptId);
    bool HasHistory(Probability item);
}
