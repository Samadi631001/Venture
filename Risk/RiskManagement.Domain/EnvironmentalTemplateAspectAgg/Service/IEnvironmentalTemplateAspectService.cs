namespace RiskManagement.Domain.EnvironmentalTemplateAspectAgg.Service;
public interface IEnvironmentalTemplateAspectService
{
    Task<bool> IsValidAsync(EnvironmentalTemplateAspect item);
}
