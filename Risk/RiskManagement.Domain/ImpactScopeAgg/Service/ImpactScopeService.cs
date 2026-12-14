namespace RiskManagement.Domain.ImpactScopeAgg.Service;

public class ImpactScopeService : IImpactScopeService
{
    public Task<bool> IsValidAsync(ImpactScope item)
    {
        if (item.Title?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
