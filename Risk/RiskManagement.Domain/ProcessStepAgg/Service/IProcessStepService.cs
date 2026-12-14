namespace RiskManagement.Domain.ProcessStepAgg.Service;
public interface IProcessStepService
{
    Task<bool> IsValidAsync(ProcessStep item);
}
