namespace RiskManagement.Domain.DominoEffectAgg.Service;

public class DominoEffectService : IDominoEffectService
{
    public Task<bool> IsValidAsync(DominoEffect item)
    {
        if (item.Title?.Length > 100) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Title)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
