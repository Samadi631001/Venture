namespace RiskManagement.Domain.EnvTemplateFeatureAgg.Service;
public interface IEnvTemplateFeatureService
{
    Task<bool> IsValidAsync(EnvTemplateFeature item);
}
