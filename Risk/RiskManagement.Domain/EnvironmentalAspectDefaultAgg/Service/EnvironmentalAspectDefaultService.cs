namespace RiskManagement.Domain.EnvironmentalAspectDefaultAgg.Service;

public class EnvironmentalAspectDefaultService : IEnvironmentalAspectDefaultService
{
    public Task<bool> IsValidAsync(EnvironmentalAspectDefault item)
    {
        if (item.StartDate?.Length > 4) return Task.FromResult(false);
        if (item.EndDate?.Length > 4) return Task.FromResult(false);
        if (item.Series?.Length > 100) return Task.FromResult(false);
        if (item.Value == null && string.IsNullOrWhiteSpace(item.StartDate) && string.IsNullOrWhiteSpace(item.EndDate) && string.IsNullOrWhiteSpace(item.Series)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
