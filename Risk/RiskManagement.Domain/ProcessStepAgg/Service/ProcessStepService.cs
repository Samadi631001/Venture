namespace RiskManagement.Domain.ProcessStepAgg.Service;

public class ProcessStepService : IProcessStepService
{
    public Task<bool> IsValidAsync(ProcessStep item)
    {
        if (item.FirstDescription?.Length > 50) return Task.FromResult(false);
        if (string.IsNullOrWhiteSpace(item.FirstDescription)) return Task.FromResult(false);
        if (item.SecondDescription?.Length > 100) return Task.FromResult(false);
        return Task.FromResult(true);
    }
}
