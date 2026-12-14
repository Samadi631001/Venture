namespace RiskManagement.Domain.DominoAffectAgg.Service;
public interface IDominoAffectService
{
    Task<bool> IsValidAsync(DominoAffect item);
}
