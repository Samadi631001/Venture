namespace RiskManagement.Domain.UrgencyAgg.Service;

public class UrgencyService : IUrgencyService
{
    public Task<bool> IsValidAsync(Urgency item)
    {
        if (item.UrgencyDescription?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.UrgencyDescription)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
