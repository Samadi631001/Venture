namespace RiskManagement.Domain.HazardTypeAgg.Service;
public interface IHazardTypeService
{
    Task<bool> IsValidAsync(HazardType item);
}
