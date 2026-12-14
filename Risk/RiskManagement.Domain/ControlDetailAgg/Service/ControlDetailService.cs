using RiskManagement.Domain.ControlHeaderAgg;
namespace RiskManagement.Domain.ControlDetailAgg.Service;

public class ControlDetailService(IControlHeaderRepository controlHeaderRepository, IControlDetailRepository controlDetailRepository, IOrganizationDirectory directory) : IControlDetailService
{
    public async Task<bool> IsValidAsync(ControlDetail item, int exceptId = 0)
    {
        if (string.IsNullOrWhiteSpace(item.Description) || string.CompareOrdinal(item.StartDate, item.EndDate) > 0 && item.EndDate != null) return false;
        if (item.ControlHeaderId is null) return false;
        if (item.StartDate?.Length > 10) return false;
        if (item.EndDate?.Length > 10) return false;
        if (item.Description?.Length > 300) return false;
        if (item.Resources?.Length > 1000) return false;
        if (item.ExecutorPositionGuid is Guid executor && (await directory.GetPositionsByGuidsAsync([executor], default)).Length != 1) return false;
        if (item.ControlHeaderId != null && !await controlHeaderRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.ControlHeaderId)) return false;
        return !await controlDetailRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid &&
            x.Id != exceptId && x.Description == item.Description);
    }
}
