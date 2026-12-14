namespace RiskManagement.Domain.ComplexityAgg.Service;

public class ComplexityService : IComplexityService
{
    public Task<bool> IsValidAsync(Complexity item)
    {
        if (item.ComplexityDescription?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ComplexityDescription)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
