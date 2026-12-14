namespace RiskManagement.Domain.VenturePositiveAgg.Service;
public interface IVenturePositiveService
{
    Task<bool> IsValidAsync(VenturePositive item);
}
