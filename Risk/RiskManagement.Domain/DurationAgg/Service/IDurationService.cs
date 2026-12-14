namespace RiskManagement.Domain.DurationAgg.Service;
public interface IDurationService
{
    Task<bool> IsValidAsync(Duration item);
}
