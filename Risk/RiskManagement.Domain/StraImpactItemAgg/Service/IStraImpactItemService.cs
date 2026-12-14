namespace RiskManagement.Domain.StraImpactItemAgg.Service;
public interface IStraImpactItemService
{
    Task<bool> IsValidAsync(StraImpactItem item);
}
