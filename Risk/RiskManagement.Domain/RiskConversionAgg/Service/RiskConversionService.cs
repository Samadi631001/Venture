using RiskManagement.Domain.RiskHeaderAgg;
namespace RiskManagement.Domain.RiskConversionAgg.Service;

public class RiskConversionService(IRiskHeaderRepository riskHeaderRepository) : IRiskConversionService
{
    public async Task<bool> IsValidAsync(RiskConversion item)
    {
        if (item.Type?.Length > 300) return false;
        if (item.Probability?.Length > 2) return false;
        if (item.Consequence?.Length > 10) return false;
        if (item.MitigationActions?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Type) && string.IsNullOrWhiteSpace(item.Description) && string.IsNullOrWhiteSpace(item.Probability) && string.IsNullOrWhiteSpace(item.Consequence) && string.IsNullOrWhiteSpace(item.MitigationActions) && item.RiskHeaderId == null && string.IsNullOrWhiteSpace(item.Comment) && string.IsNullOrWhiteSpace(item.PriorMitigationActions)) return false;
        if (item.RiskHeaderId != null && !await riskHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskHeaderId)) return false;
        return true;
    }
}
