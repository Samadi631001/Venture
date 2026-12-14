using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.FormDefinitionAgg;
using RiskManagement.Domain.FormDefinitionAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class FormDefinitionService() : IFormDefinitionService
{
    public Task<bool> IsValidAsync(FormDefinition item)
    {
        if (item.Desc?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Desc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
