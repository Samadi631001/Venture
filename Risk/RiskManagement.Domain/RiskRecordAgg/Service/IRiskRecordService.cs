namespace RiskManagement.Domain.RiskRecordAgg.Service;
public interface IRiskRecordService
{
    Task<bool> IsValidAsync(RiskRecord item);
}
