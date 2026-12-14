using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.VentureResponseAgg;
using RiskManagement.Domain.VentureResponseAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class VentureResponseService() : IVentureResponseService
{
    public Task<bool> IsValidAsync(VentureResponse item)
    {
        if (item.ResponseDesc?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.ResponseDesc)) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
