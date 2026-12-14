namespace RiskManagement.Domain.EnvTemplateOfficeAgg.Service;
public interface IEnvTemplateOfficeService
{
    Task<bool> IsValidAsync(EnvTemplateOffice item);
}
