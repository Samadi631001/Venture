namespace RiskManagement.Domain.ProcessPeriodAgg.Service;
public interface IProcessPeriodService
{
    Task<bool> IsValidAsync(ProcessPeriod item);
}
