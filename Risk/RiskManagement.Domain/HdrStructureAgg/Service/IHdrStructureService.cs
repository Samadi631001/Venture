namespace RiskManagement.Domain.HdrStructureAgg.Service;
public interface IHdrStructureService
{
    Task<bool> IsValidAsync(HdrStructure item);
}
