using Microsoft.EntityFrameworkCore;
using RiskManagement.Domain.TblConvertRiskAgg;
using RiskManagement.Domain.TblConvertRiskAgg.Service;
namespace RiskManagement.Infrastructure.Configuration.Service;
public class TblConvertRiskService(RiskManagementQueryContext context) : ITblConvertRiskService
{
    public async Task<bool> IsValidAsync(TblConvertRisk item)
    {
        if (item.Type?.Length > 300) return false;
        if (item.Probability?.Length > 2) return false;
        if (item.Consequence?.Length > 10) return false;
        if (item.RiskActions?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Type) && string.IsNullOrWhiteSpace(item.Description) && string.IsNullOrWhiteSpace(item.Probability) && string.IsNullOrWhiteSpace(item.Consequence) && string.IsNullOrWhiteSpace(item.RiskActions) && item.RiskHdrFkey == null && string.IsNullOrWhiteSpace(item.Comment) && string.IsNullOrWhiteSpace(item.RiskActionsPerior)) return false;
        if (item.RiskHdrFkey != null && !await context.Set<Domain.RiskHeaderAgg.RiskHeader>().AnyAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHdrFkey)) return false;
        return true;
    }
}
