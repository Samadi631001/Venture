namespace RiskManagement.Domain.DuranceAgg.Service;
public interface IDuranceService
{
    Task<bool> IsValidAsync(Durance item);
}
