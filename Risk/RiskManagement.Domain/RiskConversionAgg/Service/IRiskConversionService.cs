namespace RiskManagement.Domain.RiskConversionAgg.Service;
public interface IRiskConversionService
{
    Task<bool> IsValidAsync(RiskConversion item);
}
