namespace RiskManagement.Domain.ImportLayoutAgg.Service;

public class ImportLayoutService : IImportLayoutService
{
    public Task<bool> IsValidAsync(ImportLayout item)
    {
        if (item.Description?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description)) return Task.FromResult(false);
        if (item.Separator?.Length > 10) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
