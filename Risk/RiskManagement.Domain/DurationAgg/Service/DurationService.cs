namespace RiskManagement.Domain.DurationAgg.Service;

public class DurationService : IDurationService
{
    public Task<bool> IsValidAsync(Duration item)
    {
        if (item.DurationDescription?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.DurationDescription)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
