using RiskManagement.Domain.ConsequenceAgg;
using RiskManagement.Domain.ConsequenceAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ConsequenceService(IConsequenceRepository repository, IPositionContext current) : IConsequenceService
{
    public Task<bool> IsDuplicate(string value, int exceptId) =>
        repository.ExistsAsync(x => x.PositionGuid == current.PositionGuid && x.Id != exceptId && x.Title == value.Trim());
    public bool HasHistory(Consequence item) => item.HasLegacyReferences;
}
