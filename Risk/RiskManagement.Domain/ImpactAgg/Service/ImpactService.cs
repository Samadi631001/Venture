namespace RiskManagement.Domain.ImpactAgg.Service;

public class ImpactService : IImpactService
{
    public Task<bool> IsValidAsync(Impact item)
    {
        if (item.Description?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
