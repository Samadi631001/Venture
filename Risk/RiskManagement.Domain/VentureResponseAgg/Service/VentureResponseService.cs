namespace RiskManagement.Domain.VentureResponseAgg.Service;

public class VentureResponseService : IVentureResponseService
{
    public Task<bool> IsValidAsync(VentureResponse item)
    {
        if (item.ResponseDescription?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ResponseDescription)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
