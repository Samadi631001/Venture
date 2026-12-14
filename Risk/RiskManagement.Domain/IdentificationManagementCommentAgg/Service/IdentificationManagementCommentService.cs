using RiskManagement.Domain.RiskIdentificationAgg;
namespace RiskManagement.Domain.IdentificationManagementCommentAgg.Service;

public class IdentificationManagementCommentService(IRiskIdentificationRepository riskIdentificationRepository) : IIdentificationManagementCommentService
{
    public async Task<bool> IsValidAsync(IdentificationManagementComment item)
    {
        if (item.Description?.Length > 1000) return false;
        if (string.IsNullOrWhiteSpace(item.Description)) return false;
        if (item.RiskIdentificationId is null) return false;
        if (item.RiskIdentificationId != null && !await riskIdentificationRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.RiskIdentificationId)) return false;
        return true;
    }
}
