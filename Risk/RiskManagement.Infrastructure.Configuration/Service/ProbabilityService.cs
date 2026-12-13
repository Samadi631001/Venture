using RiskManagement.Domain.ProbabilityAgg;
using RiskManagement.Domain.ProbabilityAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class ProbabilityService(IProbabilityRepository repository, IPositionContext current) : IProbabilityService
{
    public Task<bool> IsDuplicate(string value, int exceptId) =>
        repository.ExistsAsync(x => x.PositionGuid == current.PositionGuid && x.Id != exceptId && x.Abbreviation == value.Trim());
    public bool HasHistory(Probability item) => item.HasLegacyReferences;
}
