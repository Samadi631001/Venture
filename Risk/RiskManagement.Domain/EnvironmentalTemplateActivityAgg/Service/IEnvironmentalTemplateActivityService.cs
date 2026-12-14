namespace RiskManagement.Domain.EnvironmentalTemplateActivityAgg.Service;
public interface IEnvironmentalTemplateActivityService
{
    Task<bool> IsValidAsync(EnvironmentalTemplateActivity item);
}
