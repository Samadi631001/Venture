namespace RiskManagement.Domain.FormDefinitionAgg.Service;

public class FormDefinitionService : IFormDefinitionService
{
    public Task<bool> IsValidAsync(FormDefinition item)
    {
        if (item.Description?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Description)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
