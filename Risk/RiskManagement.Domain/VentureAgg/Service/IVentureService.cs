namespace RiskManagement.Domain.VentureAgg.Service;
public interface IVentureService
{
    Task<bool> IsValidAsync(Venture item);
}
