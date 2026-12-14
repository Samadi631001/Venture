using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.RiskControlAgg;
using RiskManagement.Domain.RiskControlAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class RiskControlService(RiskManagementQueryContext context) : IRiskControlService
{
    public async Task<bool> IsValidAsync(RiskControl item)
    {
        if (item.PType == null && string.IsNullOrWhiteSpace(item.Comment) && item.TblMasterFkey == null && item.RiskAnalizeFkey == null && item.RiskMainFkey == null) return false;
        if (item.RiskAnalizeFkey != null && !await context.Set<Domain.RiskAnalysisAgg.RiskAnalysis>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskAnalizeFkey)) return false;
        if (item.RiskMainFkey != null && !await context.Set<Domain.RiskMainAgg.RiskMain>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskMainFkey)) return false;
        return true;
    }
}
