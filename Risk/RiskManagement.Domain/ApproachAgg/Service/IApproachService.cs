namespace RiskManagement.Domain.ApproachAgg.Service;
public interface IApproachService
{
    Task<bool> IsValidAsync(Approach item, int exceptId = 0);
}
