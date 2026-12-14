using RiskManagement.Domain.EnvironmentalTemplateActivityAgg;
namespace RiskManagement.Domain.EnvironmentalTemplateAspectAgg.Service;

public class EnvironmentalTemplateAspectService(IEnvironmentalTemplateActivityRepository environmentalTemplateActivityRepository) : IEnvironmentalTemplateAspectService
{
    public async Task<bool> IsValidAsync(EnvironmentalTemplateAspect item)
    {
        if (item.TableId == null && item.EnvironmentalTemplateActivityId == null && item.ProcessType == null) return false;
        if (item.EnvironmentalTemplateActivityId != null && !await environmentalTemplateActivityRepository.ExistsAsync(x => x.PositionGuid == item.PositionGuid && x.Id == item.EnvironmentalTemplateActivityId)) return false;
        return true;
    }
}
