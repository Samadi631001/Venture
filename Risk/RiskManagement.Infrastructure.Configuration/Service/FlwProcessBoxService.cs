using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.FlwProcessBoxAgg;
using RiskManagement.Domain.FlwProcessBoxAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class FlwProcessBoxService() : IFlwProcessBoxService
{
    public Task<bool> IsValidAsync(FlwProcessBox item)
    {
        if (item.Desc1?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.Desc1)) return Task.FromResult(false);
        if (item.Desc2?.Length > 100) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
