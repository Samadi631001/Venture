using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.DominoAffectAgg;
using RiskManagement.Domain.DominoAffectAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class DominoAffectService() : IDominoAffectService
{
    public Task<bool> IsValidAsync(DominoAffect item)
    {
        if (item.Title?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
