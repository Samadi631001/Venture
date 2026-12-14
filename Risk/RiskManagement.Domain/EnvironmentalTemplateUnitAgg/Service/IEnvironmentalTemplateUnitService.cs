namespace RiskManagement.Domain.EnvironmentalTemplateUnitAgg.Service;
public interface IEnvironmentalTemplateUnitService
{
    Task<bool> IsValidAsync(EnvironmentalTemplateUnit item);
}
