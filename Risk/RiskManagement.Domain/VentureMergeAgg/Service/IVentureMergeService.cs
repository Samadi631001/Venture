namespace RiskManagement.Domain.VentureMergeAgg.Service;
public interface IVentureMergeService
{
    Task<bool> IsValidAsync(VentureMerge item);
}
