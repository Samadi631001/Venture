namespace RiskManagement.Domain.RiskIdentificationAgg.Service;
public interface IRiskIdentificationService
{
    Task<bool> IsValidAsync(RiskIdentification item);
}
