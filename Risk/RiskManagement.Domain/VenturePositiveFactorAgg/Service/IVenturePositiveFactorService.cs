namespace RiskManagement.Domain.VenturePositiveFactorAgg.Service;
public interface IVenturePositiveFactorService
{
    Task<bool> IsValidAsync(VenturePositiveFactor item);
}
