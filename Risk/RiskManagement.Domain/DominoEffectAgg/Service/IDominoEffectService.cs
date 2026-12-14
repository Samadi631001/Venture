namespace RiskManagement.Domain.DominoEffectAgg.Service;
public interface IDominoEffectService
{
    Task<bool> IsValidAsync(DominoEffect item);
}
