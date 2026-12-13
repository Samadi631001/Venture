namespace RiskManagement.Domain.ConsequenceAgg.Service;
public interface IConsequenceService
{
    Task<bool> IsDuplicate(string value, int exceptId);
    bool HasHistory(Consequence item);
}
