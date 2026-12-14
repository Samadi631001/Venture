namespace RiskManagement.Domain.RiskSeverityAgg.Service;
public interface IRiskSeverityService
{
    Task<bool> IsValidAsync(RiskSeverity item, int exceptId = 0);
}
