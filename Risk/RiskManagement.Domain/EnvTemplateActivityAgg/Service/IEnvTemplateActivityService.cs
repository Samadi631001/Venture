namespace RiskManagement.Domain.EnvTemplateActivityAgg.Service;
public interface IEnvTemplateActivityService
{
    Task<bool> IsValidAsync(EnvTemplateActivity item);
}
