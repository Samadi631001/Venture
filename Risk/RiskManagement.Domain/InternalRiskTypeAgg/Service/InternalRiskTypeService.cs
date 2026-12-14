namespace RiskManagement.Domain.InternalRiskTypeAgg.Service;

public class InternalRiskTypeService : IInternalRiskTypeService
{
    public Task<bool> IsValidAsync(InternalRiskType item)
    {
        if (item.Description?.Length > 50) return Task.FromResult(false);
        if (item.RiskGroupName?.Length > 40) return Task.FromResult(false);
        if (item.Comment1?.Length > 1000) return Task.FromResult(false);
        if (item.Comment2?.Length > 1000) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description) && item.Type == null && string.IsNullOrWhiteSpace(item.RiskGroupName) && string.IsNullOrWhiteSpace(item.Comment1) && string.IsNullOrWhiteSpace(item.Comment2)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
