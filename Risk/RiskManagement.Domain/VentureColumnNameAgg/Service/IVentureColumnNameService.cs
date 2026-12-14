namespace RiskManagement.Domain.VentureColumnNameAgg.Service;
public interface IVentureColumnNameService
{
    Task<bool> IsValidAsync(VentureColumnName item);
}
